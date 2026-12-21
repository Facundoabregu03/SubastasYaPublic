using Application.Features.Auctions.Commands;
using Application.Features.Auctions.Handlers;
using Application.Interfaces;
using Moq;

namespace SubastasYa.UnitTest.Auctions.FinishAuctionTest
{
    public partial class FinishAuctionHandlerTest
    {
        private readonly Mock<IAuctionsRepository> _mockAuctionsRepository = new Mock<IAuctionsRepository>();
        private readonly Mock<IWalletRepository> _mockWalletRepository= new Mock<IWalletRepository>();
        private readonly Mock<IAuditService> _mockAuditService= new Mock<IAuditService>();
        private readonly Mock<INotificationService> _mockNotificationService= new Mock<INotificationService>();
        private readonly Mock<IBidRepository> _mockBidRepository= new Mock<IBidRepository>();
        private readonly Mock<INotifierRealTime> _mockNotifierRealTime= new Mock<INotifierRealTime>();

        private readonly FinishAuctionHandler _handler;
        private readonly FinishAuctionCommand _command = new FinishAuctionCommand(AuctionId: 1);

        public FinishAuctionHandlerTest()
        {
            _handler= new FinishAuctionHandler(_mockAuctionsRepository.Object, _mockWalletRepository.Object, _mockAuditService.Object, _mockNotificationService.Object, _mockBidRepository.Object, _mockNotifierRealTime.Object);
        }
    }
}
