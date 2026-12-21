using SubastasYa.Models.Notifications;

namespace SubastasYa.Services.Notifications
{
    public class NotificationsService 
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public NotificationsService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory=httpClientFactory;
        }
        public async Task<List<NotificationDto>> GetNotificationsAsync(CancellationToken ct=default)
        {
            var client = _httpClientFactory.CreateClient("Api");
            var notifications = await client.GetFromJsonAsync<List<NotificationDto>>("api/Notifications/",ct);

            return notifications ?? new List<NotificationDto>();
        }
        public async Task MarkNotificationAsReadAsync(int notificationId, CancellationToken ct = default)
        {
            var client = _httpClientFactory.CreateClient("Api");
            await client.PatchAsync($"api/Notifications/{notificationId}/read", null, ct);
        }
        public async Task<List<NotificationDto>> GetNotificationsUnreadAsync(CancellationToken ct = default)
        {
            var client = _httpClientFactory.CreateClient("Api");
            var notifications = await client.GetFromJsonAsync<List<NotificationDto>>("api/Notifications/unread", ct);

            return notifications ?? new List<NotificationDto>();
        }
        public async Task<int> GetCountNotificationsUnreadAsync(CancellationToken ct = default)
        {
            var client = _httpClientFactory.CreateClient("Api");
            var result = await client.GetFromJsonAsync<CountUnreadNotifications?>("api/Notifications/unread/count", ct);

            return result?.Count ?? 0;
        }


    }
}
