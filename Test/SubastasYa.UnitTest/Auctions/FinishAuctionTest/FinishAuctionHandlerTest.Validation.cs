using Application.Common.Exceptions;
using Domain.Constants;
using Domain.Entities;
using Moq;

namespace SubastasYa.UnitTest.Auctions.FinishAuctionTest
{
    public partial class FinishAuctionHandlerTest
    {
        [Fact]
        public async Task Handle_AuctionNotExist_ThrowNotFoundException()
        {
            _mockAuctionsRepository.Setup(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync((Auction?)null);

            var act = ()=>_handler.Handle(_command, CancellationToken.None);
            await Assert.ThrowsAsync<NotFoundException>(act);

            _mockAuctionsRepository.Verify(x => x.GetByIdAsync(_command.AuctionId, It.IsAny<CancellationToken>()), Times.Once);
            _mockAuctionsRepository.Verify(x => x.SetDesertAuctionAsync(It.IsAny<Auction>(), It.IsAny<CancellationToken>()), Times.Never);
            _mockWalletRepository.Verify(x => x.GetWalletByUserId(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        }
        [Fact]
        public async Task Handle_AuctionNotActive_ReturnsWithoutProcessing()
        {
            var auction = new Auction {Id=1, Status= StatusAuction.Finished };
            _mockAuctionsRepository.Setup(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(auction);

            await _handler.Handle(_command, CancellationToken.None);

            _mockAuctionsRepository.Verify(x => x.GetByIdAsync(_command.AuctionId, It.IsAny<CancellationToken>()), Times.Once);
            _mockAuctionsRepository.Verify(x => x.SetDesertAuctionAsync(It.IsAny<Auction>(), It.IsAny<CancellationToken>()), Times.Never);
            _mockWalletRepository.Verify(x => x.GetWalletByUserId(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        }
        [Fact]
        public async Task Handle_WalletNoExistCurrentLeader_ThrowNotFound()
        {
            var auction = new Auction { Id=1, Status= StatusAuction.Active, CurrentLeaderId=1};

            _mockAuctionsRepository.Setup(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(auction);
            _mockWalletRepository.Setup(x => x.GetWalletByUserId(It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync((Wallet?)null);

            var act = ()=> _handler.Handle(_command, CancellationToken.None);
            await Assert.ThrowsAsync<NotFoundException>(act);

            _mockAuctionsRepository.Verify(x => x.GetByIdAsync(_command.AuctionId, It.IsAny<CancellationToken>()), Times.Once);
            _mockAuctionsRepository.Verify(x => x.SetDesertAuctionAsync(It.IsAny<Auction>(), It.IsAny<CancellationToken>()), Times.Never);
            _mockWalletRepository.Verify(x => x.GetWalletByUserId(auction.CurrentLeaderId.Value, It.IsAny<CancellationToken>()), Times.Once);
            _mockAuctionsRepository.Verify(x => x.FinishAuctionAsync(auction, It.IsAny<Wallet>(), It.IsAny<Wallet>(),It.IsAny<Sale>(), It.IsAny<List<TransactionLedger>>(), It.IsAny<CancellationToken>()), Times.Never);
        }
        [Fact]
        public async Task Handle_WalletNoExistBuyer_ThrowNotFound()
        {
            var auction = new Auction { Id=1, Status= StatusAuction.Active, CurrentLeaderId=1, SellerId=2};
            var wallet = new Wallet { Id=1, UserId=1 };

            _mockAuctionsRepository.Setup(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(auction);
            _mockWalletRepository.Setup(x => x.GetWalletByUserId(1, It.IsAny<CancellationToken>())).ReturnsAsync(wallet);
            _mockWalletRepository.Setup(x => x.GetWalletByUserId(2, It.IsAny<CancellationToken>())).ReturnsAsync((Wallet?)null);


            var act = () => _handler.Handle(_command, CancellationToken.None);
            await Assert.ThrowsAsync<NotFoundException>(act);

            _mockAuctionsRepository.Verify(x => x.GetByIdAsync(_command.AuctionId, It.IsAny<CancellationToken>()), Times.Once);
            _mockAuctionsRepository.Verify(x => x.SetDesertAuctionAsync(It.IsAny<Auction>(), It.IsAny<CancellationToken>()), Times.Never);
            _mockWalletRepository.Verify(x => x.GetWalletByUserId(auction.CurrentLeaderId.Value, It.IsAny<CancellationToken>()), Times.Once);
            _mockAuctionsRepository.Verify(x => x.FinishAuctionAsync(auction, It.IsAny<Wallet>(), It.IsAny<Wallet>(), It.IsAny<Sale>(), It.IsAny<List<TransactionLedger>>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
