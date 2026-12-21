using Application.Common.Exceptions;
using Application.DTOs.Notification;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;

namespace Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationsRepository;
        private readonly IUserRepository _usersRepository;
        private readonly INotifierRealTime _notifier;
        private readonly IMapper _mapper;

        public NotificationService(INotificationRepository notificationsRepository, IUserRepository usersRepository, INotifierRealTime notifier, IMapper mapper)
        {
            _notificationsRepository = notificationsRepository;
            _usersRepository=usersRepository;
            _notifier=notifier;
            _mapper=mapper;
        }
        public async Task CreatedAndSendAsync(Notification notification, int userId, CancellationToken ct)
        {
            if (notification is null) throw new ConflictException("Notificacion no valida");
            var user = await _usersRepository.GetByIdAsync(userId, ct);
            if (user is null) throw new NotFoundException("No se encontro al usuario");
            notification.UserId = user.Id;
            notification.CreatedAt = DateTime.UtcNow;
            notification.IsRead = false;
            await _notificationsRepository.AddNotificationAsync(notification, ct);
            var notificationDto = _mapper.Map<Notification, NotificationDto>(notification);
            await _notifier.NotifyUserNotification(user.Uid, notificationDto, ct);

        }
    }
}
