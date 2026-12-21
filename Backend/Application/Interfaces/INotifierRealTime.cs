using Application.DTOs.Bid;
using Application.DTOs.Notification;

namespace Application.Interfaces
{
    public interface INotifierRealTime
    {
        public Task NotifyNewBid(CreateBidNotify bid, CancellationToken ct);
        public Task NotifyAuctionFinish(int auctionId, object payload, CancellationToken ct);
        public Task NotifyUserNotification(Guid userUid, NotificationDto notificationDto, CancellationToken ct);
        public Task NotifyAuctionFinished(int auctionId, CancellationToken ct);

    }
}
