using Application.Common.Exceptions;
using Domain.Entities;
using Moq;

namespace SubastasYa.UnitTest.Auctions.CreateAuctionTest
{
    public partial class CreateAuctionHandlerTest
    {
        [Fact]
        public async Task Handle_UserUidIsNull_ThrowUnauthorizedException()
        {
            _mockCurrentUserService.Setup(x => x.Uid).Returns((Guid?)null);

            var _command = CreateValidCommand();
            using (_command.image)
            {
                var act = () => _handler.Handle(_command, CancellationToken.None);

                await Assert.ThrowsAsync<UnauthorizedException>(act);

                _mockCurrentUserService.VerifyGet(x => x.Uid, Times.Once);
                _mockUserRepository.Verify(x => x.GetByUidAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
            }        
        } 
        [Fact]
        public async Task Handle_UserDoesNotExist_ThrowNotFoundException()
        {
            var uid = Guid.NewGuid();

            _mockCurrentUserService.Setup(x=> x.Uid).Returns(uid);
            _mockUserRepository.Setup(x=>x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

            var _command = CreateValidCommand();

            using (_command.image)
            {
                var act = ()=>_handler.Handle(_command, CancellationToken.None);
                await Assert.ThrowsAsync<NotFoundException>(act);

                _mockUserRepository.Verify(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>()), Times.Once);
                _mockImageStorageService.Verify(x=> x.SaveAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()),Times.Never);
                _mockAuctionsRepository.Verify(x=>x.AddAsync(It.IsAny<Auction>(), It.IsAny<CancellationToken>()), Times.Never);
                _mockAuditService.Verify(x=>x.LogAsync(It.IsAny<string>(),It.IsAny<int>(),It.IsAny<string>(),It.IsAny<int?>(),It.IsAny<object>(),It.IsAny<CancellationToken>()),Times.Never);
            }
        }
    }
}
