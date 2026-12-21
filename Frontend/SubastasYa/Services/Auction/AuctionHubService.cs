using Microsoft.AspNetCore.SignalR.Client;
using SubastasYa.Models.Bid;
using SubastasYa.Services.User;

namespace SubastasYa.Services.Auction
{
    public class AuctionHubService : IAsyncDisposable
    {
        private readonly HubConnection _hubConnection;

        public event Action<CreateBidNotify>? CreateBidNotify;
        public event Action<int>? AuctionFinishedNotify;
        public event Action? AuctionFinishNotify;
        private readonly HashSet<int> _joinedAuction=new();

        public HubConnectionState ConnectionState =>_hubConnection.State;
        public event Action<HubConnectionState>? ConnectionStateChanged;

        public AuctionHubService(IHttpClientFactory httpClientFactory, TokenService tokenService)
        {
            var apiClient = httpClientFactory.CreateClient("Api");
            var apiBaseAddress = apiClient.BaseAddress ?? throw new InvalidOperationException("No se configuro la URL de la api");
            var hubUrl = new Uri(apiBaseAddress, "/hubs/subasta");

            _hubConnection = new HubConnectionBuilder().WithUrl(hubUrl, options =>
            {
                options.AccessTokenProvider = async () => await tokenService.GetTokenAsync();
            }).WithAutomaticReconnect().Build();

            _hubConnection.On<CreateBidNotify>("NewBid",
            bid =>
            {
                CreateBidNotify?.Invoke(bid);
            });

            _hubConnection.On("AuctionFinish",
            () =>
            {
                AuctionFinishNotify?.Invoke();
            });
            _hubConnection.On<int>("AuctionFinished", auctionId =>
            {
                AuctionFinishedNotify?.Invoke(auctionId);
            });

            _hubConnection.Reconnecting += error =>
            {
                ConnectionStateChanged?.Invoke(HubConnectionState.Reconnecting);
                return Task.CompletedTask;
            };

            _hubConnection.Reconnected
                 += async connectionId =>
                 {
                     foreach (var aucionId in _joinedAuction)
                     {
                         await _hubConnection.InvokeAsync("InAuction", aucionId);
                     }
                     ConnectionStateChanged?.Invoke(HubConnectionState.Connected);
                 };
            _hubConnection.Closed += error =>
            {
                ConnectionStateChanged?.Invoke(HubConnectionState.Disconnected);
                return Task.CompletedTask;
            };

        }
        public async Task<HubConnectionState> ConnectAsync(CancellationToken ct=default)
        {
            if (_hubConnection.State != HubConnectionState.Disconnected ) return _hubConnection.State;
            await _hubConnection.StartAsync(ct);
            ConnectionStateChanged?.Invoke(HubConnectionState.Connected);
            return _hubConnection.State;
        }
        public async ValueTask DisposeAsync()
        {
            await _hubConnection.DisposeAsync();
        }
        public async Task InAuctionAsync(int auctionId, CancellationToken ct = default)
        {
            if (_hubConnection.State != HubConnectionState.Connected) throw new InvalidOperationException("No hay una conexion activa para la subasta");
            if (_joinedAuction.Contains(auctionId)) return;

            await _hubConnection.InvokeAsync("InAuction", auctionId, ct);

            _joinedAuction.Add(auctionId);
        }
        public async Task ExitAuctionAsync(int auctionId, CancellationToken ct = default)
        {
            if (!_joinedAuction.Contains(auctionId)) return;
            if (_hubConnection.State == HubConnectionState.Connected)
            {
                await _hubConnection.InvokeAsync("ExitAuction", auctionId, ct);
            }

            _joinedAuction.Remove(auctionId);
        }
    }
}
