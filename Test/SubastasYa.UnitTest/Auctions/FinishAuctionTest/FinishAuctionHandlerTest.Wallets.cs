using Domain.Constants;
using Domain.Entities;
using Moq;

namespace SubastasYa.UnitTest.Auctions.FinishAuctionTest
{
    public partial class FinishAuctionHandlerTest
    {
        [Fact]
        public async Task Handle_ChangeInWallets()
        {
            var amount = 1000m;

            var auction = new Auction{Id = 1,SellerId = 2,CurrentPrice = amount,CurrentLeaderId = 1,Status= StatusAuction.Active};

            var buyerWallet = new Wallet{Id = 1,UserId = 1,BalanceHeld = amount,BalanceTotal = 1000m};

            var sellerWallet = new Wallet{Id = 2,UserId = 2,BalanceHeld = 0m,BalanceTotal = 1500m};

            Wallet? buyerWalletCallback = null;
            Wallet? sellerWalletCallback = null;
            List<TransactionLedger>? transactionsCallback = null;

            _mockAuctionsRepository.Setup(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(auction);

            _mockWalletRepository.Setup(x => x.GetWalletByUserId(1, It.IsAny<CancellationToken>())).ReturnsAsync(buyerWallet);

            _mockWalletRepository.Setup(x => x.GetWalletByUserId(2, It.IsAny<CancellationToken>())).ReturnsAsync(sellerWallet);

            _mockAuctionsRepository.Setup(x => x.FinishAuctionAsync(auction,buyerWallet,sellerWallet,It.IsAny<Sale>(),It.IsAny<List<TransactionLedger>>(),It.IsAny<CancellationToken>()))
                .Callback<Auction, Wallet, Wallet, Sale, List<TransactionLedger>, CancellationToken>((a, buyer, seller, sale, transactions, ct) =>{buyerWalletCallback = buyer;sellerWalletCallback = seller;transactionsCallback = transactions;});
            _mockBidRepository.Setup(x => x.GetIdByUserParticipatedInAuctions(auction.Id, It.IsAny<CancellationToken>())).ReturnsAsync(new List<int>());

            await _handler.Handle(_command, CancellationToken.None);

            _mockAuctionsRepository.Verify(x => x.FinishAuctionAsync(auction,buyerWallet,sellerWallet,It.IsAny<Sale>(),It.IsAny<List<TransactionLedger>>(),It.IsAny<CancellationToken>()),Times.Once);

            _mockNotifierRealTime.Verify(x => x.NotifyAuctionFinished(auction.Id, It.IsAny<CancellationToken>()),Times.Once);

            _mockNotificationService.Verify(x => x.CreatedAndSendAsync(It.IsAny<Notification>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
            Assert.NotNull(buyerWalletCallback);
            Assert.NotNull(sellerWalletCallback);
            Assert.NotNull(transactionsCallback);

            Assert.Equal(0m, buyerWalletCallback.BalanceTotal);
            Assert.Equal(0m, buyerWalletCallback.BalanceHeld);

            Assert.Equal(2500m, sellerWalletCallback.BalanceTotal);
            Assert.Equal(0m, sellerWalletCallback.BalanceHeld);

            Assert.Equal(2, transactionsCallback.Count);

            Assert.Equal(TypeTransaction.Charge, transactionsCallback[0].Type);
            Assert.Equal(sellerWallet.Id, transactionsCallback[0].WalletId);
            Assert.Equal(amount, transactionsCallback[0].Amount);

            Assert.Equal(TypeTransaction.Pay, transactionsCallback[1].Type);
            Assert.Equal(buyerWallet.Id, transactionsCallback[1].WalletId);
            Assert.Equal(amount, transactionsCallback[1].Amount);
        }
    }
}