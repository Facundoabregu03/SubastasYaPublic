using Application.DTOs.Notification;
using MediatR;

namespace Application.Features.Notifications.Queries
{
    public record GetUnreadNotificationsByUserQuery():IRequest<List<NotificationDto>>;
}
