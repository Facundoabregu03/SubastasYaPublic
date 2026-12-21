using Microsoft.AspNetCore.SignalR.Client;
using SubastasYa.Models.Notifications;
using SubastasYa.Services.User;

namespace SubastasYa.Services.Notifications
{
    public class NotificationsHubService : IAsyncDisposable
    {
        private readonly HubConnection _hubConnection;


        public event Action<NotificationDto>? NotificationReceived;
        public HubConnectionState ConnectionState => _hubConnection.State;
        public NotificationsHubService(IHttpClientFactory httpClientFactory, TokenService tokenService)
        {
            var apiClient = httpClientFactory.CreateClient("Api");
            var apiBaseAddress = apiClient.BaseAddress ?? throw new InvalidOperationException("No se configuro la URL de la api");
            var hubUrl = new Uri(apiBaseAddress, "/hubs/notificaciones");

            _hubConnection = new HubConnectionBuilder().WithUrl(hubUrl, options =>
            {
                options.AccessTokenProvider = async () => await tokenService.GetTokenAsync();
            }).WithAutomaticReconnect().Build();

            _hubConnection.On<NotificationDto>("NewNotification", notificationDto =>
            {
                Console.WriteLine($"SIGNALR RECIBIDO: {notificationDto.Id}");
                NotificationReceived?.Invoke(notificationDto);
            });
        }
        public async Task StartAsync(CancellationToken ct = default)
        {
            if (_hubConnection.State == HubConnectionState.Connected || _hubConnection.State == HubConnectionState.Connecting) return;
            await _hubConnection.StartAsync(ct);
        }
        
        public async ValueTask DisposeAsync()
        {
            await _hubConnection.DisposeAsync();
        }
    }
}
