using System.Collections.Concurrent;

namespace BrilliantSystem.Web.Services;

/// <summary>
/// Circuit-scoped guard that collapses duplicate mutating requests (double / triple
/// clicks) into a single HTTP call. It is injected into every <see cref="ApiClient"/>
/// inside the same Blazor circuit, so the protection works across the whole
/// application without touching individual pages.
///
/// A request is considered a duplicate of another when both share the same
/// signature (HTTP method + url + serialized body) and either:
///   * the first one is still in-flight, or
///   * the first one finished within the duplicate window.
/// In both cases the second caller receives the same result as the first and no
/// extra HTTP request is sent.
/// </summary>
public sealed class RequestGuard
{
    private sealed class Entry
    {
        public object? Result;
        public Task<object?>? Pending;
        public DateTime ExpiresAt;
    }

    private readonly ConcurrentDictionary<string, Entry> _entries = new(StringComparer.Ordinal);
    private readonly ILogger<RequestGuard> _logger;

    public RequestGuard(ILogger<RequestGuard> logger) => _logger = logger;

    public async Task<object?> ExecuteAsync(
        string key,
        Func<CancellationToken, Task<object?>> action,
        TimeSpan duplicateWindow,
        CancellationToken ct)
    {
        Prune();

        if (_entries.TryGetValue(key, out var existing))
        {
            if (existing.Pending is not null && !existing.Pending.IsCompleted)
            {
                _logger.LogWarning("Duplicate request suppressed (in-flight): {Key}", key);
                return await existing.Pending;
            }

            if (duplicateWindow > TimeSpan.Zero && DateTime.UtcNow < existing.ExpiresAt)
            {
                _logger.LogWarning("Duplicate request suppressed (cooldown): {Key}", key);
                return existing.Result;
            }

            // The cooldown is over. A finished entry must not stay in the map:
            // TryAdd below would fail and return its stale result forever.
            _entries.TryRemove(key, out _);
        }

        var tcs = new TaskCompletionSource<object?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var entry = new Entry { Pending = tcs.Task };

        if (!_entries.TryAdd(key, entry))
        {
            var current = _entries[key];
            return current.Pending is not null ? await current.Pending : current.Result;
        }

        try
        {
            var result = await action(ct);

            entry.Result = result;
            entry.ExpiresAt = duplicateWindow > TimeSpan.Zero ? DateTime.UtcNow.Add(duplicateWindow) : DateTime.MinValue;
            entry.Pending = null;

            if (duplicateWindow <= TimeSpan.Zero)
                _entries.TryRemove(key, out _);

            tcs.SetResult(result);
            return result;
        }
        catch (Exception ex)
        {
            _entries.TryRemove(key, out _);
            tcs.SetException(ex);
            throw;
        }
    }

    private void Prune()
    {
        if (_entries.Count < 512) return;

        var now = DateTime.UtcNow;
        foreach (var kvp in _entries)
        {
            if (kvp.Value.Pending is null && kvp.Value.ExpiresAt < now)
                _entries.TryRemove(kvp.Key, out _);
        }
    }
}
