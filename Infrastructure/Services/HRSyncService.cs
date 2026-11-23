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
    public class HRSyncService : IHostedService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<HRSyncService> _logger;
        private Timer? _timer;
        private bool _running;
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
            _timer = new Timer(SyncNow, null, _startupDelay, _interval);
            return Task.CompletedTask;
        }

        private void SyncNow(object? state)
        {
            if (_running)
            {
                _logger.LogInformation("Hr sync already running; skipping this tick.");
                return;
            }

            _running = true;
            _ = Task.Run(async () =>
            {
                try
                {
                    await NotifyHr();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Hr sync failed.");
                }
                finally
                {
                    _running = false;
                }
            });
        }

        private async Task NotifyHr(CancellationToken cancellationToken = default)
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
            var _unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            try
            {
                var employees = _unitOfWork.Repository<Employee>().Query(e => e.Status != EmployeeStatus.Terminated)
                    .Include(e => e.ContractRenews
                    .OrderByDescending(c => c.RenewDate)
                    .Take(1));
                foreach (var employee in employees)
                {
                    if (employee.BirthDay.Month == DateTime.Now.Month && employee.BirthDay.Day == DateTime.Now.Day)
                    {
                        await notificationService.SendToRoleAsync("HR", "Birthday", $"{employee.Name} has a birthday today!", cancellationToken);
                    }
                    if ((employee.ContractRenews.Any() && employee.ContractRenews.First().RenewDate.AddYears(1).AddMonths(-2) == DateOnly.FromDateTime(DateTime.Now.Date)) || (employee.HiringDate.AddYears((int)employee.GetServiceYears() + 1).AddMonths(-2) == DateTime.Now.Date))
                    {
                        await notificationService.SendToRoleAsync("HR", "ContractRenewal", $"{employee.Name}'s contract is up for renewal in 2 months!", cancellationToken);
                    }
                    else if ((employee.ContractRenews.Any() && employee.ContractRenews.First().RenewDate.AddYears(1).AddMonths(-1) == DateOnly.FromDateTime(DateTime.Now.Date)) || (employee.HiringDate.AddYears((int)employee.GetServiceYears() + 1).AddMonths(-1) == DateTime.Now.Date))
                    {
                        await notificationService.SendToRoleAsync("HR", "ContractRenewal", $"{employee.Name}'s contract is up for renewal in 1 month!", cancellationToken);
                    }
                    else if ((employee.ContractRenews.Any() && employee.ContractRenews.First().RenewDate.AddYears(1) == DateOnly.FromDateTime(DateTime.Now.Date)) || (employee.HiringDate.AddYears((int)employee.GetServiceYears() + 1) == DateTime.Now.Date))
                    {
                        await notificationService.SendToRoleAsync("HR", "ContractRenewal", $"{employee.Name}'s contract is up for renewal today!", cancellationToken);
                    }

                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while starting HR sync service.");
            }
        }
        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("HR sync service stopping.");
            _timer?.Change(Timeout.Infinite, Timeout.Infinite);
            _timer?.Dispose();
            await Task.CompletedTask;
        }
    }
}
