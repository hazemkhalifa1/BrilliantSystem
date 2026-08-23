using BrilliantSystem.Application.Interfaces.Notifications;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Infrastructure.Services;

/// <summary>
/// Firebase Cloud Messaging service. Stores FCM device tokens per user in
/// the database and sends push notifications through the Firebase Admin SDK
/// (<see cref="FirebaseMessaging.DefaultInstance"/>). Gracefully no-ops when
/// Firebase is not configured so the rest of the system keeps working.
/// </summary>
public sealed class FirebaseService : IFirebaseService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<FirebaseService> _logger;

    public FirebaseService(IUnitOfWork unitOfWork, ILogger<FirebaseService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task SendAsync(string userId, string title, string message, CancellationToken ct = default)
    {
        if (!Guid.TryParse(userId, out var userGuid))
        {
            return;
        }

        if (!IsFirebaseInitialized())
        {
            _logger.LogWarning("Firebase is not initialized; push notification to user {UserId} was skipped.", userId);
            return;
        }

        var devices = await _unitOfWork.Repository<UserDeviceToken>()
            .GetAsync(t => t.UserId == userGuid, ct);

        if (devices.Count == 0)
        {
            return;
        }

        foreach (var device in devices)
        {
            try
            {
                var fcmMessage = new Message
                {
                    // Registration token issued by the Firebase client SDK.
                    Fid = device.Token,
                    Notification = new FirebaseAdmin.Messaging.Notification
                    {
                        Title = title,
                        Body = message,
                    },
                };

                await FirebaseMessaging.DefaultInstance.SendAsync(fcmMessage, ct);
            }
            catch (FirebaseMessagingException ex) when (IsInvalidToken(ex))
            {
                // The device token is no longer valid (uninstalled app / logged
                // out). Remove it so we stop trying this dead device.
                _unitOfWork.Repository<UserDeviceToken>().Delete(device);
                _logger.LogInformation("Removed invalid FCM token for user {UserId}.", userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send push notification to user {UserId}.", userId);
            }
        }

        await _unitOfWork.CompleteAsync(ct);
    }

    public async Task RegisterDeviceTokenAsync(string userId, string token, string? deviceName = null, CancellationToken ct = default)
    {
        if (!Guid.TryParse(userId, out var userGuid))
        {
            return;
        }

        // Upsert: the same token moving between users (e.g. reinstall) just
        // re-associates the existing row instead of creating a duplicate.
        var existing = await _unitOfWork.Repository<UserDeviceToken>()
            .SingleOrDefaultAsync(t => t.Token == token, ct);

        if (existing is null)
        {
            await _unitOfWork.Repository<UserDeviceToken>().AddAsync(new UserDeviceToken
            {
                Id = Guid.NewGuid(),
                UserId = userGuid,
                Token = token,
                DeviceName = deviceName,
            }, ct);
        }
        else
        {
            existing.UserId = userGuid;
            existing.DeviceName = deviceName;
            _unitOfWork.Repository<UserDeviceToken>().Update(existing);
        }

        await _unitOfWork.CompleteAsync(ct);
    }

    /// <summary>
    /// <see cref="FirebaseApp.DefaultInstance"/> throws when the default app
    /// has not been created yet, so initialization state is probed this way.
    /// </summary>
    private static bool IsFirebaseInitialized()
    {
        try
        {
            _ = FirebaseApp.DefaultInstance;
            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    private static bool IsInvalidToken(FirebaseMessagingException ex)
        => ex.MessagingErrorCode is MessagingErrorCode.Unregistered or MessagingErrorCode.SenderIdMismatch
            || ex.Message.Contains("registration-token-not-found", StringComparison.OrdinalIgnoreCase);
}
