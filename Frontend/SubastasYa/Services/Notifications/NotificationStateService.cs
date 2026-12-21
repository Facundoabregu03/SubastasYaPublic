using SubastasYa.Models.Notifications;

namespace SubastasYa.Services.Notifications
{
    public class NotificationStateService : IDisposable
    {
        private readonly NotificationsService _notificationsService;
        private readonly NotificationsHubService _notificationHubService;
        private bool _initialized;
        public IReadOnlyList<NotificationDto> ListNotification { get; private set; } = new List<NotificationDto>();

        public int NotificationCount => ListNotification.Count(n => !n.IsRead);

        public event Action? OnChange;
        public event Action<NotificationDto>? OnNotificationReceived;
        public NotificationStateService(NotificationsService notificationsService, NotificationsHubService notificationHubService)
        {
            _notificationsService=notificationsService;
            _notificationHubService=notificationHubService;

            _notificationHubService.NotificationReceived += HandleNotificationReceived;
        }
        public async Task InitializeAsync(CancellationToken ct = default)
        {
            if (_initialized) return;
            await _notificationHubService.StartAsync(ct);

            var notifications = await _notificationsService.GetNotificationsUnreadAsync();

            foreach (var notification in notifications)
            {
                AddNotification(notification);
            }
            _initialized = true;

        }
        private void HandleNotificationReceived(NotificationDto notificationDto)
        {
            bool isNew=AddNotification(notificationDto);

            if (isNew)
            {
                OnNotificationReceived?.Invoke(notificationDto);
            }

        }
        private bool AddNotification(NotificationDto notificationDto)
        {
            if (notificationDto.IsRead || ListNotification.Any(n => n.Id == notificationDto.Id)) return false;

            ListNotification = ListNotification.Append(notificationDto).ToList();
            Console.WriteLine($"Nueva notificación incorporada: {notificationDto.Id}");
            OnChange?.Invoke();
            return true;
        }
        public async Task MarkAsReadAsync(int notificationId, CancellationToken ct = default)
        {
            var notification = ListNotification.FirstOrDefault(n => n.Id==notificationId);
            if (notification is null) return;


            await _notificationsService.MarkNotificationAsReadAsync(notification.Id, ct);

            ListNotification = ListNotification.Where(n => n.Id!=notificationId).ToList();
            OnChange?.Invoke();
        }
        public void Dispose()
        {
             _notificationHubService.NotificationReceived -= HandleNotificationReceived;
        }
    }
}
