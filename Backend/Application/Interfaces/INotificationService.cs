
using Domain.Entities;

namespace Application.Interfaces
{
    public interface INotificationService
    {
         Task CreatedAndSendAsync(Notification notification, int userId, CancellationToken ct);
    }
}
