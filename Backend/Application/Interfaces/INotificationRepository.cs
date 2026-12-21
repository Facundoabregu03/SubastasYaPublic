using Domain.Entities;

namespace Application.Interfaces
{
    public interface INotificationRepository
    {
        Task<Notification?> GetByIdAsync(int id, CancellationToken ct);
        Task AddNotificationAsync(Notification notification, CancellationToken ct);
        Task<List<Notification>> GetNotificationsByUserIdAsync(int userId, CancellationToken ct);
        Task MarkNotificationAsReadAsync(int notificationId, int userId, CancellationToken ct);
        Task<ICollection<Notification>> GetNotificationsUnread(int userId, CancellationToken ct);
        Task<int> CountNotificationUnread(int UserId, CancellationToken ct);
    }
}
