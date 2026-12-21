using Application.Common.Exceptions;
using Domain.Constants;
using Domain.Entities;
using Moq;

namespace SubastasYa.UnitTest.Bids.CreateBidHandlerTest
{
    public partial class CreateBidHandlerTest
    {
        [Fact]
        public async Task Handle_UserUidIsNull_ThrowUnauthorizedException()
        {
            _currentUserServiceMock.Setup(x => x.Uid).Returns((Guid?)null);

            var act = () => _handler.Handle(_command, CancellationToken.None);

            await Assert.ThrowsAsync<UnauthorizedException>(act);

            _currentUserServiceMock.VerifyGet(x => x.Uid, Times.Once);
        }

        [Fact]
        public async Task Handle_UserDoesNotExist_ThrowNotFoundException()
        {
            var uid = Guid.NewGuid();

            _currentUserServiceMock.Setup(x => x.Uid).Returns((Guid?)uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);


            var act = () => _handler.Handle(_command, CancellationToken.None);

            await Assert.ThrowsAsync<NotFoundException>(act);

            _userRepositoryMock.Verify(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>()), Times.Once);
            _walletRepositoryMock.Verify(x => x.GetWalletByUserUid(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_UserWalletDoesNotExist_ThrowNotFoundException()
        {
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };

            _currentUserServiceMock.Setup(x => x.Uid).Returns((Guid?)uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>())).ReturnsAsync((Wallet?)null);

            var act = () => _handler.Handle(_command, CancellationToken.None);

            await Assert.ThrowsAsync<NotFoundException>(act);

            _walletRepositoryMock.Verify(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>()), Times.Once);
            _auctionsRepositoryMock.Verify(x => x.GetByIdAsync(_command.AuctionId, It.IsAny<CancellationToken>()), Times.Never);

        }

        [Fact]
        public async Task Handle_AuctionDoesNotExist_ThrowNotFoundException()
        {
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var wallet = new Wallet { Id=1, UserId=user.Id };

            _currentUserServiceMock.Setup(x => x.Uid).Returns((Guid?)uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>())).ReturnsAsync(wallet);
            _auctionsRepositoryMock.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Auction?)null);

            var act = () => _handler.Handle(_command, CancellationToken.None);

            await Assert.ThrowsAsync<NotFoundException>(act);

            _auctionsRepositoryMock.Verify(x => x.GetByIdAsync(_command.AuctionId, It.IsAny<CancellationToken>()), Times.Once);

            _bidRepositoryMock.Verify(x => x.GetHighestBidByAuctionId(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);

        }

        [Fact]
        public async Task Handle_StateAuctionIsNotActive_ThrowConflictException()
        {
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var wallet = new Wallet { UserId=user.Id };
            var auction = new Auction { Id=1, Status=StatusAuction.Finished };

            _currentUserServiceMock.Setup(x => x.Uid).Returns((Guid?)uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>())).ReturnsAsync(wallet);
            _auctionsRepositoryMock.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(auction);

            var act = () => _handler.Handle(_command, CancellationToken.None);

            await Assert.ThrowsAsync<ConflictException>(act);

            _auctionsRepositoryMock.Verify(x => x.GetByIdAsync(_command.AuctionId, It.IsAny<CancellationToken>()), Times.Once);
            _auditServiceMock.Verify(x => x.LogAsync(EntityLogs.Auction, _command.AuctionId, ActionLog.BidRejectedForAuctionNotActive, user.Id,
               It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Once);
            _bidRepositoryMock.Verify(x => x.GetHighestBidByAuctionId(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_UserOwnAuction_ThrowConflictException()
        {
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var wallet = new Wallet { Id=user.Id, UserId=user.Id };
            var auction = new Auction { Id=1, Status=StatusAuction.Active, SellerId=user.Id };

            _currentUserServiceMock.Setup(x => x.Uid).Returns((Guid?)uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>())).ReturnsAsync(wallet);
            _auctionsRepositoryMock.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(auction);

            var act = () => _handler.Handle(_command, CancellationToken.None);

            await Assert.ThrowsAsync<ConflictException>(act);

            _auctionsRepositoryMock.Verify(x => x.GetByIdAsync(auction.Id, It.IsAny<CancellationToken>()), Times.Once);
            _bidRepositoryMock.Verify(x => x.GetHighestBidByAuctionId(auction.Id, It.IsAny<CancellationToken>()), Times.Never);

        }

        [Fact]
        public async Task Handle_UserIsAlreadyHighestBidder_ThrowConflictException()
        {
            var uid = Guid.NewGuid();
            var usuario = new User { Id=1, Uid=uid };
            var billetera = new Wallet { Id=usuario.Id, UserId=usuario.Id };
            var subasta = new Auction { Id=1, Status=StatusAuction.Active };
            var puja = new Bid { Id=1, BuyerId=usuario.Id };

            _currentUserServiceMock.Setup(x => x.Uid).Returns(uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(usuario);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(uid, It.IsAny<CancellationToken>())).ReturnsAsync(billetera);
            _auctionsRepositoryMock.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(subasta);
            _bidRepositoryMock.Setup(x => x.GetHighestBidByAuctionId(subasta.Id, It.IsAny<CancellationToken>())).ReturnsAsync(puja);

            var act = () => _handler.Handle(_command, CancellationToken.None);

            await Assert.ThrowsAsync<ConflictException>(act);

            _bidRepositoryMock.Verify(x => x.GetHighestBidByAuctionId(subasta.Id, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_InsufficientAmount_ThrowConflicException()
        {
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var wallet = new Wallet { Id=user.Id, UserId=user.Id, BalanceTotal=13000, BalanceHeld=1000 };
            var auction = new Auction { Id=1, Status=StatusAuction.Active, CurrentPrice=16000, MinimumIncrement=1000 };
            var bid = new Bid { Id=1, Amount=16000 };

            _currentUserServiceMock.Setup(x => x.Uid).Returns((Guid?)uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>())).ReturnsAsync(wallet);
            _auctionsRepositoryMock.Setup(x => x.GetByIdAsync(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(auction);
            _bidRepositoryMock.Setup(x => x.GetHighestBidByAuctionId(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(bid);

            var act = () => _handler.Handle(_command, CancellationToken.None);
            await Assert.ThrowsAsync<ConflictException>(act);

            _bidRepositoryMock.Verify(x => x.GetHighestBidByAuctionId(auction.Id, It.IsAny<CancellationToken>()), Times.Once);
            _auditServiceMock.Verify(x => x.LogAsync(EntityLogs.Auction, auction.Id, ActionLog.BidRejectedInsufficientAmount, user.Id,
                It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_InsufficientBid_ThrowConflictException()
        {
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var wallet = new Wallet { Id=user.Id, UserId=user.Id, BalanceTotal=13000, BalanceHeld=2000 };
            var auction = new Auction { Id=1, Status=StatusAuction.Active, CurrentPrice=11000, MinimumIncrement=1000 };
            var bid = new Bid { Id=1, Amount=11000 };


            _currentUserServiceMock.Setup(x => x.Uid).Returns((Guid?)uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>())).ReturnsAsync(wallet);
            _auctionsRepositoryMock.Setup(x => x.GetByIdAsync(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(auction);
            _bidRepositoryMock.Setup(x => x.GetHighestBidByAuctionId(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(bid);

            var act = () => _handler.Handle(_command, CancellationToken.None);

            await Assert.ThrowsAsync<ConflictException>(act);


            _auditServiceMock.Verify(x => x.LogAsync(EntityLogs.Wallet, wallet.Id, ActionLog.BidRejectedForInsufficientBalance, user.Id,
               It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Once);

            _walletRepositoryMock.Verify(x => x.GetWalletByUserId(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        }
        [Fact]
        public async Task Handle_PreviousBidderWalletDoesNotExist_ThrowsNotFoundException()
        {
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var wallet = new Wallet { Id=user.Id, UserId=user.Id, BalanceTotal=13000, BalanceHeld=0 };
            var auction = new Auction { Id=1, Status=StatusAuction.Active, CurrentPrice=9000, MinimumIncrement=1000 };
            var bid = new Bid { Id=1, Amount=9000, BuyerId=3 };

            _currentUserServiceMock.Setup(x => x.Uid).Returns((Guid?)uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>())).ReturnsAsync(wallet);
            _auctionsRepositoryMock.Setup(x => x.GetByIdAsync(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(auction);
            _bidRepositoryMock.Setup(x => x.GetHighestBidByAuctionId(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(bid);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserId(bid.BuyerId, It.IsAny<CancellationToken>())).ReturnsAsync((Wallet?)null);

            var act = () => _handler.Handle(_command, CancellationToken.None);

            await Assert.ThrowsAsync<NotFoundException>(act);

            _walletRepositoryMock.Verify(x => x.GetWalletByUserId(bid.BuyerId, It.IsAny<CancellationToken>()), Times.Once);

        }
    }
}
