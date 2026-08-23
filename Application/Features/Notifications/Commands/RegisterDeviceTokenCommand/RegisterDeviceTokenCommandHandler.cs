using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces.Notifications;
using MediatR;

namespace BrilliantSystem.Application.Features.Notifications.Commands;

/// <summary>
/// Persists the FCM token through <see cref="IFirebaseService"/> (which owns
/// token storage). Re-registering an existing token simply re-associates it
/// with the current user instead of duplicating the row.
/// </summary>
public sealed class RegisterDeviceTokenCommandHandler : ICommandHandler<RegisterDeviceTokenCommand, Unit>
{
    private readonly IFirebaseService _firebaseService;

    public RegisterDeviceTokenCommandHandler(IFirebaseService firebaseService)
        => _firebaseService = firebaseService;

    public async Task<Unit> Handle(RegisterDeviceTokenCommand request, CancellationToken cancellationToken)
    {
        await _firebaseService.RegisterDeviceTokenAsync(
            request.UserId,
            request.DeviceToken,
            request.DeviceName,
            cancellationToken);

        return Unit.Value;
    }
}
