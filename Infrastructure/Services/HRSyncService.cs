using BrilliantSystem.Application.Interfaces.Notifications;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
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
            });
        }

        private async Task NotifyHr(CancellationToken cancellationToken = default)
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            await using var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
            await using var _unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            try
            {
                var employees = await _unitOfWork.Repository<Employee>().GetAllAsync();
                foreach (var employee in employees)
                {
                    if (employee.BirthDay.Month == DateTime.Now.Month && employee.BirthDay.Day == DateTime.Now.Day)
                    {
                        await notificationService.SendToRoleAsync("HR", "Birthday", $"{employee.Name} has a birthday today!", cancellationToken);
                    }
                    if (employee.HiringDate.AddYears((int)employee.GetServiceYears() + 1) == DateTime.Now.Date)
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
            await Task.CompletedTask;
        }
    }
}
