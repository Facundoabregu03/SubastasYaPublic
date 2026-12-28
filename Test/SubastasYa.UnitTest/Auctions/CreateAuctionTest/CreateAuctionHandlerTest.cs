using Application.Features.Auctions.Commands;
using Application.Features.Auctions.Handlers;
using Application.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace SubastasYa.UnitTest.Auctions.CreateAuctionTest
{
    public partial class CreateAuctionHandlerTest
    {

        private readonly Mock<IAuctionsRepository> _mockAuctionsRepository = new Mock<IAuctionsRepository>();
        private readonly Mock<IUserRepository> _mockUserRepository= new Mock<IUserRepository>();
        private readonly Mock<ICurrentUserService> _mockCurrentUserService= new Mock<ICurrentUserService>();
        private readonly Mock<IImageStorageService> _mockImageStorageService= new Mock<IImageStorageService>();
        private readonly Mock<IAuditService> _mockAuditService= new Mock<IAuditService>();
        private readonly Mock<ILogger<CreateAuctionHandler>> _mockLogger= new Mock<ILogger<CreateAuctionHandler>>();

        private readonly CreateAuctionHandler _handler;

        public CreateAuctionHandlerTest()
        {
            _handler = new CreateAuctionHandler(_mockAuctionsRepository.Object, _mockUserRepository.Object, _mockCurrentUserService.Object,
                _mockImageStorageService.Object, _mockAuditService.Object, _mockLogger.Object);
        }
        private CreateAuctionCommand CreateValidCommand()
        {
            var now = DateTime.UtcNow;

            return new CreateAuctionCommand(
                Title: "Subasta de prueba",
                Description: "Subasta creada para los test",
                BasePrice: 1000m,
                MinimumIncrement: 100m,
                StartDate: now.AddHours(1),
                FinishDate: now.AddHours(12),
                CategoryId: 1,
                image: new MemoryStream(new byte[] { 1, 2, 3 }),
                filename: "image.jpg",
                contentType: "image/jpeg"
                );
        }
    }
}
