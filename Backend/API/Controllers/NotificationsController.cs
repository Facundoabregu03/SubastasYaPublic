using Application.Features.Notifications.Commands;
using Application.Features.Notifications.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public NotificationsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        public async Task<IActionResult> GetNotifications( CancellationToken ct)
        {
            var result = await _mediator.Send(new GetNotificationByUserQuery(),ct);
            return Ok(result);
        }
        [HttpPatch("{notificationId}/read")]
        public async Task<IActionResult> MarkNotificationAsRead(int notificationId, CancellationToken ct)
        {
                await _mediator.Send(new MarkNotificationCommand(notificationId), ct);
                return NoContent();

        }
        [HttpGet("unread")]
        public async Task<IActionResult> GetUnreadNotifications(CancellationToken ct)
        {
            var result = await _mediator.Send(new GetUnreadNotificationsByUserQuery(),ct);
            return Ok(result);
        }
        [HttpGet("unread/count")]
        public async Task<IActionResult> GetCountNotificationUnread(CancellationToken ct)
        {
            var count = await _mediator.Send(new CountNotificationUnreadQuery(), ct);
            return Ok(new { Count = count });
        }

    }
}
