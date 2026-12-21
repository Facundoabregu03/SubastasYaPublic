using Application.Common.Exceptions;
using Domain.Constants;
using Domain.Entities;
using Moq;

namespace SubastasYa.UnitTest.Bids.CreateBidHandlerTest
{
    public partial class CreateBidHandlerTest
    {
        [Fact]
        public async Task Handle_BidConfirm()
        {
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var wallet = new Wallet { Id=user.Id, UserId=user.Id, BalanceTotal=13000, BalanceHeld=0 };
            var auction = new Auction { Id=1,SellerId=2, Status=StatusAuction.Active, CurrentPrice=9000, MinimumIncrement=1000, FinishDate= DateTime.UtcNow.AddHours(1)};

            _currentUserServiceMock.Setup(x => x.Uid).Returns((Guid?)uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>())).ReturnsAsync(wallet);
            _auctionsRepositoryMock.Setup(x => x.GetByIdAsync(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(auction);
            _bidRepositoryMock.Setup(x=> x.GetHighestBidByAuctionId(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync((Bid?)null);

            List<TransactionLedger>? transactionLedgersCallback = null;
            List<Wallet>? walletsCallback =null;
            Bid? bidCallback = null;

            _bidRepositoryMock.Setup(x=> x.AddBidAsync(It.IsAny<Bid>(),It.IsAny<List<TransactionLedger>>(), It.IsAny<List<Wallet>>(), It.IsAny<Auction>(), It.IsAny<CancellationToken>()))
            .Callback<Bid, List<TransactionLedger>, List<Wallet>, Auction, CancellationToken>(
                (bid, transactions, wallets,auction, ct) =>
                {
                    transactionLedgersCallback=transactions;
                    walletsCallback= wallets;
                    bidCallback=bid;
                }).Returns(Task.CompletedTask);

             await _handler.Handle(_command, CancellationToken.None);

            Assert.NotNull(transactionLedgersCallback);
            Assert.Single(transactionLedgersCallback);

            Assert.NotNull(walletsCallback);
            Assert.Single(walletsCallback);

            Assert.NotNull(bidCallback);


            Assert.Equal( wallet.Id,transactionLedgersCallback[0].WalletId);
            Assert.Equal(TypeTransaction.Retention,transactionLedgersCallback[0].Type);

            Assert.Equal(_command.Amount, walletsCallback[0].BalanceHeld);
            Assert.Equal(_command.Amount, bidCallback.Amount); 

            Assert.Equal(wallet.UserId, walletsCallback[0].UserId); 

            _bidRepositoryMock.Verify(x=> x.AddBidAsync(It.IsAny<Bid>(),It.IsAny<List<TransactionLedger>>()
            , It.IsAny<List<Wallet>>(), It.IsAny<Auction>(), It.IsAny<CancellationToken>()),Times.Once);
                      
        }

        [Fact]
        public async Task Handle_ExisteAnteriorPuja()
        {
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var wallet = new Wallet { Id=user.Id, UserId=user.Id, BalanceTotal=13000, BalanceHeld=0 };
            var bid = new Bid {Id=1, Amount=9000, BuyerId=3};
            var auction = new Auction { Id=1,SellerId=2, Status=StatusAuction.Active, CurrentPrice=9000, MinimumIncrement=1000,  FinishDate= DateTime.UtcNow.AddHours(1)};
            var beforeUser = new User { Id=3, Uid=Guid.NewGuid()};
            var beforeWallet = new Wallet { Id=beforeUser.Id, UserId=beforeUser.Id, BalanceTotal=15000, BalanceHeld=9000};
            //var notification = new Notification { Type=  TypeNotifications.NewBid, AuctionId=auction.Id};

            _currentUserServiceMock.Setup(x => x.Uid).Returns((Guid?)uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>())).ReturnsAsync(wallet);
            _auctionsRepositoryMock.Setup(x => x.GetByIdAsync(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(auction);
            _bidRepositoryMock.Setup(x=> x.GetHighestBidByAuctionId(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(bid);
            _walletRepositoryMock.Setup(x=> x.GetWalletByUserId(beforeUser.Id, It.IsAny<CancellationToken>())).ReturnsAsync(beforeWallet);
            _bidRepositoryMock.Setup(x => x.GetIdByUserParticipatedInAuctions(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(new List<int>());
            _notificationServiceMock.Setup(x => x.CreatedAndSendAsync(It.IsAny<Notification>(), bid.BuyerId, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);


            List<TransactionLedger>? transactionLedgersCallback = null;
            List<Wallet>? walletsCallback = null;
            Bid? bidCallback = null;


            _bidRepositoryMock.Setup(x=> x.AddBidAsync(It.IsAny<Bid>(),It.IsAny<List<TransactionLedger>>(), It.IsAny<List<Wallet>>(), It.IsAny<Auction>(), It.IsAny<CancellationToken>()))
            .Callback<Bid, List<TransactionLedger>, List<Wallet>, Auction, CancellationToken>(
                (bid, transactions, wallets,auction, ct) =>
                {
                    transactionLedgersCallback=transactions;
                    walletsCallback= wallets;
                    bidCallback=bid;
                }).Returns(Task.CompletedTask);
                
                await _handler.Handle(_command, CancellationToken.None);

                Assert.NotNull(transactionLedgersCallback);
                Assert.NotNull(bidCallback);
                Assert.NotNull(walletsCallback);

                Assert.Equal(2,transactionLedgersCallback.Count);
                Assert.Equal(2, walletsCallback.Count);
                Assert.Contains(transactionLedgersCallback, x=>x.WalletId==beforeWallet.Id && x.Type==TypeTransaction.Release && x.Amount==bid.Amount);
                Assert.Contains(transactionLedgersCallback, x=>x.WalletId==wallet.Id && x.Type==TypeTransaction.Retention && x.Amount==_command.Amount);
                Assert.Contains(walletsCallback, x=> x.Id == beforeWallet.Id && x.BalanceHeld==0);
                Assert.Contains(walletsCallback, x=> x.Id == wallet.Id && x.BalanceHeld==_command.Amount);
                Assert.Equal(_command.Amount, bidCallback.Amount);
                Assert.Equal(user.Id, bidCallback.BuyerId);

                _bidRepositoryMock.Verify(x=> x.AddBidAsync(It.IsAny<Bid>(),It.IsAny<List<TransactionLedger>>()
            , It.IsAny<List<Wallet>>(), It.IsAny<Auction>(), It.IsAny<CancellationToken>()),Times.Once);
            _notificationServiceMock.Verify(x => x.CreatedAndSendAsync(It.IsAny<Notification>(), bid.BuyerId, It.IsAny<CancellationToken>()), Times.Once);
        }
               [Fact]
        public async Task Handle_AddBidAsync_ThrowConflictException()
        {
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var wallet = new Wallet { Id=user.Id, UserId=user.Id, BalanceTotal=13000, BalanceHeld=0 };
            var auction = new Auction { Id=1, SellerId=2, Status=StatusAuction.Active, CurrentPrice=9000, MinimumIncrement=1000, FinishDate= DateTime.UtcNow.AddSeconds(180) };

            _currentUserServiceMock.Setup(x => x.Uid).Returns((Guid?)uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>())).ReturnsAsync(wallet);
            _auctionsRepositoryMock.Setup(x => x.GetByIdAsync(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(auction);
            _bidRepositoryMock.Setup(x => x.GetHighestBidByAuctionId(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync((Bid?)null);

            var exception = new ConflictException("La subasta recibio otra puja en este momento");
            _bidRepositoryMock.Setup(x => x.AddBidAsync(It.IsAny<Bid>(), It.IsAny<List<TransactionLedger>>(), It.IsAny<List<Wallet>>(), It.IsAny<Auction>(), It.IsAny<CancellationToken>())).ThrowsAsync(exception);

            var result = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(_command, CancellationToken.None));

            Assert.Equal(exception.Message, result.Message);

            _bidRepositoryMock.Verify(x => x.AddBidAsync(It.IsAny<Bid>(), It.IsAny<List<TransactionLedger>>(), It.IsAny<List<Wallet>>(), It.IsAny<Auction>(), It.IsAny<CancellationToken>()), Times.Once);
            _auditServiceMock.Verify(x => x.LogAsync(EntityLogs.Auction, auction.Id, ActionLog.BidRejectedForConcurrency, user.Id, It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Once);
            _auditServiceMock.Verify(x => x.LogAsync(EntityLogs.Auction, auction.Id, ActionLog.BidPlaced, user.Id, It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Never);
            _auditServiceMock.Verify(x => x.LogAsync(EntityLogs.Wallet, wallet.Id, ActionLog.BalanceHeldForBid, user.Id, It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Never);
        }

    }
}