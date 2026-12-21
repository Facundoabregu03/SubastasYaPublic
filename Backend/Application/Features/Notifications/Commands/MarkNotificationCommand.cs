using MediatR;

namespace Application.Features.Notifications.Commands
{
    public record MarkNotificationCommand(int NotificationId) : IRequest;
}
