using Domain.Constants;
using Domain.Entities;
using Moq;

namespace SubastasYa.UnitTest.Auctions.FinishAuctionTest
{
    public partial class FinishAuctionHandlerTest
    {
        [Fact]
        public async Task Handle_SetAuctionDesert_NoExistBid()
        {
            var auction = new Auction { Id=1, Status= StatusAuction.Active, CurrentLeaderId=null, SellerId=1};
            string? typeCallback = null;
            int? entityCallback = null;
            string? actionCallback = null;
            int? idCallback = null;

            _mockAuctionsRepository.Setup(x => x.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>())).ReturnsAsync(auction);
            _mockAuditService.Setup(x => x.LogAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<object>(), It.IsAny<CancellationToken>()))
                .Callback<string, int, string, int?, object, CancellationToken>(
                (t, entityId, action, id, details, ct) => { typeCallback = t; entityCallback=entityId; actionCallback=action; idCallback=id; });
            await _handler.Handle(_command, CancellationToken.None);

            _mockAuctionsRepository.Verify(x => x.SetDesertAuctionAsync(auction, It.IsAny<CancellationToken>()), Times.Once);
            _mockNotifierRealTime.Verify(x => x.NotifyAuctionFinished(auction.Id, It.IsAny<CancellationToken>()), Times.Once);
           _mockNotificationService.Verify(x => x.CreatedAndSendAsync(It.IsAny<Notification>(),auction.SellerId ,It.IsAny<CancellationToken>()), Times.Once);
            _mockWalletRepository.Verify(x => x.GetWalletByUserId(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);

            Assert.Equal(EntityLogs.Auction, typeCallback);
            Assert.Equal(ActionLog.AuctionDesert, actionCallback);
            Assert.Equal(auction.Id,entityCallback);
            Assert.Null(idCallback);
        }
    }
}
