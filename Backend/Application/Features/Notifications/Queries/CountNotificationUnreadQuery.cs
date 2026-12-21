using MediatR;

namespace Application.Features.Notifications.Queries
{
    public record CountNotificationUnreadQuery() : IRequest<int>;
}
