using Domain.Constants;
using Domain.Entities;
using Moq;

namespace SubastasYa.UnitTest.Bids.CreateBidHandlerTest
{
    public partial class CreateBidHandlerTest
    {
        [Fact]
        public async Task Handle_AuctionFinishesWithin60Seconds_ExtendsFinishDateAndLogsSniping() {
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var wallet = new Wallet { Id=user.Id, UserId=user.Id, BalanceTotal=13000, BalanceHeld=0 };
            var bid = new Bid { Id=1, Amount=9000, BuyerId=3 };
            var auction = new Auction { Id=1, SellerId=2, Status=StatusAuction.Active, CurrentPrice=9000, MinimumIncrement=1000, FinishDate= DateTime.UtcNow.AddSeconds(59) };
            var beforeUser = new User { Id=3, Uid=Guid.NewGuid() };
            var beforeWallet = new Wallet { Id=beforeUser.Id, UserId=beforeUser.Id, BalanceTotal=15000, BalanceHeld=9000 };
            DateTime beforeDateFinish = auction.FinishDate;

            _currentUserServiceMock.Setup(x => x.Uid).Returns((Guid?)uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>())).ReturnsAsync(wallet);
            _auctionsRepositoryMock.Setup(x => x.GetByIdAsync(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(auction);
            _bidRepositoryMock.Setup(x => x.GetHighestBidByAuctionId(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(bid);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserId(beforeUser.Id, It.IsAny<CancellationToken>())).ReturnsAsync(beforeWallet);
            _bidRepositoryMock.Setup(x => x.GetIdByUserParticipatedInAuctions(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(new List<int>());
            _notificationServiceMock.Setup(x => x.CreatedAndSendAsync(It.IsAny<Notification>(), bid.BuyerId, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            await _handler.Handle(_command, CancellationToken.None);

            Assert.Equal(beforeDateFinish.AddMinutes(2),auction.FinishDate);

            _bidRepositoryMock.Verify(x => x.AddBidAsync(It.IsAny<Bid>(), It.IsAny<List<TransactionLedger>>()
        , It.IsAny<List<Wallet>>(), It.IsAny<Auction>(), It.IsAny<CancellationToken>()), Times.Once);
            _auditServiceMock.Verify(x => x.LogAsync(EntityLogs.Auction, auction.Id, ActionLog.SnipingDetected, user.Id,
               It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Once);
            _notificationServiceMock.Verify(x => x.CreatedAndSendAsync(It.IsAny<Notification>(), bid.BuyerId, It.IsAny<CancellationToken>()), Times.Once);

        }
        [Fact]
        public async Task Handle_AuctionFinishesOutput60Seconds_NotExtendsFinishDateAndLogsSniping()
        {
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var wallet = new Wallet { Id=user.Id, UserId=user.Id, BalanceTotal=13000, BalanceHeld=0 };
            var bid = new Bid { Id=1, Amount=9000, BuyerId=3 };
            var auction = new Auction { Id=1, SellerId=2, Status=StatusAuction.Active, CurrentPrice=9000, MinimumIncrement=1000, FinishDate= DateTime.UtcNow.AddSeconds(180) };
            var beforeUser = new User { Id=3, Uid=Guid.NewGuid() };
            var beforeWallet = new Wallet { Id=beforeUser.Id, UserId=beforeUser.Id, BalanceTotal=15000, BalanceHeld=9000 };
            DateTime finishDate = auction.FinishDate;

            _currentUserServiceMock.Setup(x => x.Uid).Returns((Guid?)uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>())).ReturnsAsync(wallet);
            _auctionsRepositoryMock.Setup(x => x.GetByIdAsync(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(auction);
            _bidRepositoryMock.Setup(x => x.GetHighestBidByAuctionId(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(bid);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserId(beforeUser.Id, It.IsAny<CancellationToken>())).ReturnsAsync(beforeWallet);
            _bidRepositoryMock.Setup(x => x.GetIdByUserParticipatedInAuctions(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(new List<int>());
            _notificationServiceMock.Setup(x => x.CreatedAndSendAsync(It.IsAny<Notification>(), bid.BuyerId, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

            await _handler.Handle(_command, CancellationToken.None);


            Assert.Equal(finishDate, auction.FinishDate);
            _bidRepositoryMock.Verify(x => x.AddBidAsync(It.IsAny<Bid>(), It.IsAny<List<TransactionLedger>>()
        , It.IsAny<List<Wallet>>(), It.IsAny<Auction>(), It.IsAny<CancellationToken>()), Times.Once);
            _auditServiceMock.Verify(x => x.LogAsync(EntityLogs.Auction, auction.Id, ActionLog.SnipingDetected, user.Id,
               It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Never);
            _notificationServiceMock.Verify(x => x.CreatedAndSendAsync(It.IsAny<Notification>(), bid.BuyerId, It.IsAny<CancellationToken>()), Times.Once);

        }
    }
}