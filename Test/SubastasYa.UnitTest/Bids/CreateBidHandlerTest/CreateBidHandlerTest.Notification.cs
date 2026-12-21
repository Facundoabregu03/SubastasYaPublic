using Application.DTOs.Bid;
using Domain.Constants;
using Domain.Entities;
using Moq;

namespace SubastasYa.UnitTest.Bids.CreateBidHandlerTest
{
    public partial class CreateBidHandlerTest
{
    
        [Fact]
        public async Task Handle_SuccessfulBid_NotifiesAuctionParticipants()
        {
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var wallet = new Wallet { Id=user.Id, UserId=user.Id, BalanceTotal=13000, BalanceHeld=0 };
            var beforeUser = new User { Id=3, Uid=Guid.NewGuid() };
            var beforeWallet = new Wallet { Id=beforeUser.Id, UserId=beforeUser.Id, BalanceTotal=15000, BalanceHeld=9000 };
            var bid = new Bid { Id=1, Amount=9000, BuyerId=beforeUser.Id };
            var auction = new Auction { Id=1, SellerId=2, Status=StatusAuction.Active, CurrentPrice=9000, MinimumIncrement=1000, FinishDate=DateTime.UtcNow.AddMinutes(120) };
            List<int> listParticipants = new List<int>() { 1, 3, 4, 5 };

            _currentUserServiceMock.Setup(x => x.Uid).Returns((Guid?)uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>())).ReturnsAsync(wallet);
            _auctionsRepositoryMock.Setup(x => x.GetByIdAsync(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(auction);
            _bidRepositoryMock.Setup(x => x.GetHighestBidByAuctionId(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(bid);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserId(beforeUser.Id, It.IsAny<CancellationToken>())).ReturnsAsync(beforeWallet);
            _notifierRealTimeMock.Setup(x => x.NotifyNewBid(It.IsAny<CreateBidNotify>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            _bidRepositoryMock.Setup(x => x.GetIdByUserParticipatedInAuctions(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(listParticipants);
            var notifications = new List<(Notification notification, int userId)>();
            
            _notificationServiceMock.Setup(x => x.CreatedAndSendAsync(It.IsAny<Notification>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .Callback<Notification, int, CancellationToken>(
                (notification, id ,ct ) => notifications.Add((notification,id))).Returns(Task.CompletedTask);

            await _handler.Handle(_command, CancellationToken.None);

            _notifierRealTimeMock.Verify(x => x.NotifyNewBid(It.Is<CreateBidNotify>(n => n.AuctionId==auction.Id && n.CurrentPrice==_command.Amount), It.IsAny<CancellationToken>()), Times.Once);

            Assert.Equal(3, notifications.Count);

            Assert.Contains(notifications, x => x.userId == beforeUser.Id && x.notification.Type == TypeNotifications.Outbid);
            Assert.Contains(notifications, x => x.userId == listParticipants[2] && x.notification.Type == TypeNotifications.NewBid);
            Assert.Contains(notifications, x => x.userId == listParticipants[3] && x.notification.Type == TypeNotifications.NewBid);

            Assert.DoesNotContain(notifications, x => x.userId == user.Id);
        }

}
}
