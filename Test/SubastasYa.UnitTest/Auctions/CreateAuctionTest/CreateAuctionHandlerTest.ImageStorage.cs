using Moq;
using Application.Common.Exceptions;
using Domain.Entities;

namespace SubastasYa.UnitTest.Auctions.CreateAuctionTest
{
    public partial class CreateAuctionHandlerTest
    {
        [Fact]
        public async Task Handle_ImageStorageError_ThrowImageStorageException()
        {
            var uid = Guid.NewGuid();
            var user = new User
            {
                Id=1,
                Uid= uid
            };

            _mockCurrentUserService.Setup(x=>x.Uid).Returns(uid);
            _mockUserRepository.Setup(x=> x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            
            _mockImageStorageService.Setup(x=>x.SaveAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ThrowsAsync(new ImageStorageException("Hubo un error en la carga de la imagen de la subasta"));

            var _command= CreateValidCommand();
            using (_command.image)
            {
                var act = ()=> _handler.Handle(_command,CancellationToken.None);
                await Assert.ThrowsAsync<ImageStorageException>(act);
                _mockAuctionsRepository.Verify(x=>x.AddAsync(It.IsAny<Auction>(), It.IsAny<CancellationToken>()), Times.Never);
                _mockAuditService.Verify(x=>x.LogAsync(It.IsAny<string>(),It.IsAny<int>(),It.IsAny<string>(),It.IsAny<int?>(),It.IsAny<object>(),It.IsAny<CancellationToken>()),Times.Never);
            }
        }
    }
}
