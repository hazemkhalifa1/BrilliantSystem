using BrilliantSystem.Application.Interfaces.Notifications;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Infrastructure.Services
{
    public class HRSyncService : IHostedService, IDisposable
    {
        private static readonly (Func<DateOnly, DateOnly> Offset, string MessageSuffix)[] RenewalMilestones =
        [
            (d => d.AddMonths(-3), "in 3 months!"),
            (d => d.AddMonths(-2), "in 2 months!"),
            (d => d.AddMonths(-1), "in 1 month!"),
            (d => d.AddDays(-21), "in 3 weeks!"),
            (d => d.AddDays(-14), "in 2 weeks!"),
            (d => d.AddDays(-7), "in 1 week!"),
            (d => d.AddDays(-1), "tomorrow!"),
            (d => d, "today!"),
        ];

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<HRSyncService> _logger;
        private Timer? _timer;
        private CancellationTokenSource? _cts;
        private int _running;
        private readonly TimeSpan _interval = TimeSpan.FromDays(1);
        private readonly TimeSpan _startupDelay = TimeSpan.FromSeconds(10);

        public HRSyncService(IServiceScopeFactory scopeFactory, ILogger<HRSyncService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Hr sync service starting. First pull in {Delay}s.", _startupDelay.TotalSeconds);
            _cts = new CancellationTokenSource();
            _timer = new Timer(SyncNow, null, _startupDelay, _interval);
            return Task.CompletedTask;
        }

        private void SyncNow(object? state)
        {
            if (Interlocked.CompareExchange(ref _running, 1, 0) != 0)
            {
                _logger.LogInformation("Hr sync already running; skipping this tick.");
                return;
            }

            var token = _cts?.Token ?? CancellationToken.None;
            _ = Task.Run(async () =>
            {
                try
                {
                    await NotifyHr(token);
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested)
                {
                    // Service is stopping.
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Hr sync failed.");
                }
                finally
                {
                    Interlocked.Exchange(ref _running, 0);
                }
            }, token);
        }

        private async Task NotifyHr(CancellationToken cancellationToken = default)
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
            var _unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            try
            {
                var today = DateOnly.FromDateTime(DateTime.Now);
                var todayStartUtc = DateTime.Today.ToUniversalTime();
                var todayEndUtc = DateTime.Today.AddDays(1).ToUniversalTime();

                var sentTodayRows = await _unitOfWork.Repository<Notification>()
                    .Query(n => n.CreatedAt >= todayStartUtc
                             && n.CreatedAt < todayEndUtc
                             && (n.Title == "Birthday" || n.Title == "ContractRenewal"))
                    .AsNoTracking()
                    .Select(n => new { n.Title, n.Message })
                    .ToListAsync(cancellationToken);

                var sentToday = sentTodayRows
                    .Select(n => (n.Title, n.Message))
                    .ToHashSet();

                var employees = await _unitOfWork.Repository<Employee>()
                    .Query(e => e.Status != EmployeeStatus.Terminated)
                    .AsNoTracking()
                    .Include(e => e.ContractRenews
                        .OrderByDescending(c => c.RenewDate)
                        .Take(1))
                    .ToListAsync(cancellationToken);

                foreach (var employee in employees)
                {
                    if (employee.BirthDay.Month == today.Month && employee.BirthDay.Day == today.Day)
                    {
                        var birthdayMessage = $"{employee.Name} has a birthday today!";
                        if (sentToday.Add(("Birthday", birthdayMessage)))
                        {
                            await notificationService.SendToRoleAsync("HR", "Birthday", birthdayMessage, cancellationToken);
                        }
                    }

                    var nextRenewalDate = GetNextRenewalDate(employee, today);

                    foreach (var (offset, suffix) in RenewalMilestones)
                    {
                        if (offset(nextRenewalDate) == today)
                        {
                            var renewalMessage = $"{employee.Name}'s contract is up for renewal {suffix}";
                            if (sentToday.Add(("ContractRenewal", renewalMessage)))
                            {
                                await notificationService.SendToRoleAsync("HR", "ContractRenewal", renewalMessage, cancellationToken);
                            }
                            break;
                        }
                    }
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during HR sync notification.");
            }
        }

        private static DateOnly GetNextRenewalDate(Employee employee, DateOnly today)
        {
            if (employee.ContractRenews.Count > 0)
            {
                return employee.ContractRenews[0].RenewDate;
            }

            var hireDate = DateOnly.FromDateTime(employee.HiringDate);
            var yearsSinceHire = today.Year - hireDate.Year;
            var candidate = hireDate.AddYears(yearsSinceHire);

            // Today is only a renewal day if at least one full year has passed since hiring.
            if (candidate < today || candidate == hireDate)
            {
                candidate = hireDate.AddYears(yearsSinceHire + 1);
            }

            return candidate;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("HR sync service stopping.");
            _timer?.Change(Timeout.Infinite, Timeout.Infinite);
            _cts?.Cancel();
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
            _cts?.Dispose();
        }
    }
}
