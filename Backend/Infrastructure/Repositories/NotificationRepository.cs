using Application.DTOs.Notification;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly AppDbContext _context;
        public NotificationRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Notification?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.Notifications.FirstOrDefaultAsync(x => x.Id == id, ct);
        }
        public async Task AddNotificationAsync(Notification notification, CancellationToken ct)
        {
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync(ct);
        }
        public async Task<List<Notification>> GetNotificationsByUserIdAsync(int userId, CancellationToken ct)
        {
            return await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .AsNoTracking().ToListAsync(ct);
        }
        public async Task MarkNotificationAsReadAsync(int notificationId,int userId,  CancellationToken ct)
        {
            var notification = await _context.Notifications.FirstOrDefaultAsync(n=> n.Id==notificationId && n.UserId==userId, ct);
           if(notification is null)
                return;
            notification.IsRead = true;
            await _context.SaveChangesAsync(ct);
        }
        public async Task<ICollection<Notification>> GetNotificationsUnread(int userId, CancellationToken ct)
        {
            var notification = await _context.Notifications.AsNoTracking().Where(n=>n.UserId==userId && n.IsRead==false).OrderByDescending(n => n.CreatedAt).ToListAsync(ct);
            return notification;
        }
        public async Task<int> CountNotificationUnread(int UserId, CancellationToken ct)
        {
            return await _context.Notifications.Where(n=>n.UserId==UserId && !n.IsRead).CountAsync(ct);
        }
    }
}
