using BrilliantSystem.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BrilliantSystem.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class BaseAPIController : ControllerBase
    {
        private ISender _mediator = null!;
        protected ISender Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

        protected Guid CurrentUserId
            => Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;

        protected Guid CurrentEmployeeId =>
    Guid.TryParse(
        User.FindFirstValue("EmpId"),
        out var id)
        ? id
        : Guid.Empty;

        protected bool HasAnyPermission(params string[] permissions)
            => User.IsInRole(Roles.Admin)
               || permissions.Any(p => User.HasClaim(c =>
                   c.Type == Permissions.ClaimType
                   && string.Equals(c.Value, p, StringComparison.OrdinalIgnoreCase)));
    }
}
