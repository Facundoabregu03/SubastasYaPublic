using API.Hubs;
using Application.DTOs.Bid;
using Application.DTOs.Notification;
using Application.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace API.Services
{
    public class SignalRNotifier : INotifierRealTime
    {
        private readonly IHubContext<AuctionHub> _hubContext;
        private readonly IHubContext<NotificationHub> _notificationHubContext;
        public SignalRNotifier(IHubContext<AuctionHub> hubContext, IHubContext<NotificationHub> notificationHubContext)
        {
            _hubContext=hubContext;
            _notificationHubContext=notificationHubContext;
        }
        public Task NotifyNewBid(CreateBidNotify bid, CancellationToken ct)
        {
            return _hubContext.Clients.Group(AuctionHub.GroupAuctions(bid.AuctionId)).SendAsync("NewBid", bid, ct);
        }
        public Task NotifyAuctionFinish(int subastaId, object payload, CancellationToken ct)
        {
           return _hubContext.Clients.Group(AuctionHub.GroupAuctions(subastaId)).SendAsync("AuctionFinish", payload, ct);

        }
        public Task NotifyUserNotification(Guid userUid, NotificationDto notificationDto, CancellationToken ct)
        {
                        return _notificationHubContext.Clients.User(userUid.ToString()).SendAsync("NewNotification", notificationDto, ct);
        }
        public Task NotifyAuctionFinished(int auctionId, CancellationToken ct)
        {
            return _hubContext.Clients.All.SendAsync("AuctionFinished", auctionId, ct);
        }
    }
}
