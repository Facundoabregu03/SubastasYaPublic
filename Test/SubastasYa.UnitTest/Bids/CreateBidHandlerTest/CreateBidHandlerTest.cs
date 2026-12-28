using Application.Features.Bids.Commands;
using Application.Features.Bids.Handlers;
using Application.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace SubastasYa.UnitTest.Bids.CreateBidHandlerTest
{
    public partial class CreateBidHandlerTest
    {
        private readonly Mock<IBidRepository> _bidRepositoryMock = new Mock<IBidRepository>();
        private readonly Mock<IAuctionsRepository> _auctionsRepositoryMock = new Mock<IAuctionsRepository>();
        private readonly Mock<ICurrentUserService> _currentUserServiceMock = new Mock<ICurrentUserService>();
        private readonly Mock<IWalletRepository> _walletRepositoryMock = new Mock<IWalletRepository>();
        private readonly Mock<IUserRepository> _userRepositoryMock = new Mock<IUserRepository>();
        private readonly Mock<IAuditService> _auditServiceMock = new Mock<IAuditService>();
        private readonly Mock<INotifierRealTime> _notifierRealTimeMock = new Mock<INotifierRealTime>();
        private readonly Mock<INotificationService> _notificationServiceMock = new Mock<INotificationService>();
        private readonly Mock<ILogger<CreateBidHandler>> _mockLogger= new Mock<ILogger<CreateBidHandler>>();


        private readonly CreateBidHandler _handler;
        private readonly CreateBidCommand _command = new CreateBidCommand(AuctionId: 1, Amount: 12000);
        public CreateBidHandlerTest()
        {
            _handler = new CreateBidHandler(_bidRepositoryMock.Object, _currentUserServiceMock.Object, _auctionsRepositoryMock.Object,
                 _userRepositoryMock.Object, _walletRepositoryMock.Object, _auditServiceMock.Object, _notifierRealTimeMock.Object,
                  _notificationServiceMock.Object, _mockLogger.Object);
        }
 
    }
}
