using Moq;
using Application.Common.Exceptions;
using Domain.Entities;
using Domain.Constants;
using Microsoft.EntityFrameworkCore;

namespace SubastasYa.UnitTest.Auctions.CreateAuctionTest
{
    public partial class CreateAuctionHandlerTest
    {
        [Fact]
        public async Task Handle_CreateAuctionWithExit()
        {
            var now = DateTime.UtcNow;
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var url = "/uploads/subastas/image.jpeg";
            Auction? auctionCallback = null;

            _mockCurrentUserService.Setup(x => x.Uid).Returns(uid);
            _mockUserRepository.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _mockImageStorageService.Setup(x => x.SaveAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(url);
            _mockAuctionsRepository.Setup(x => x.AddAsync(It.IsAny<Auction>(), It.IsAny<CancellationToken>())).Callback<Auction, CancellationToken>((a, ct) => auctionCallback=a).ReturnsAsync(1);

            var _command = CreateValidCommand();
            using (_command.image)
            {
                var result = await _handler.Handle(_command, CancellationToken.None);

                Assert.Equal(1, result);

                _mockAuditService.Verify(x => x.LogAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Once);
                _mockAuctionsRepository.Verify(x => x.AddAsync(It.IsAny<Auction>(),It.IsAny<CancellationToken>()),Times.Once);
                Assert.NotNull(auctionCallback);
                Assert.Equal(_command.Title, auctionCallback.Title);
                Assert.Equal(_command.Description, auctionCallback.Description);
                Assert.Equal(_command.CategoryId, auctionCallback.CategoryId);
                Assert.Equal(_command.FinishDate, auctionCallback.FinishDate);
                Assert.Equal(_command.StartDate, auctionCallback.StartDate);
                Assert.Equal(_command.MinimumIncrement, auctionCallback.MinimumIncrement);
                Assert.Equal(_command.BasePrice, auctionCallback.BasePrice);
                Assert.Equal(url, auctionCallback.ImageUrl);
                Assert.Equal(user, auctionCallback.Seller);
                Assert.Equal(_command.BasePrice, auctionCallback.CurrentPrice);
                Assert.Equal(StatusAuction.Schedule, auctionCallback.Status);
            }
        }
        [Fact]
        public async Task Handle_CreateAuctionWithStartDateReached_SetsStatusActive()
        {
            var now = DateTime.UtcNow;
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var url = "/uploads/subastas/image.jpeg";
            Auction? auctionCallback = null;

            _mockCurrentUserService.Setup(x => x.Uid).Returns(uid);
            _mockUserRepository.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _mockImageStorageService.Setup(x => x.SaveAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(url);
            _mockAuctionsRepository.Setup(x => x.AddAsync(It.IsAny<Auction>(), It.IsAny<CancellationToken>())).Callback<Auction, CancellationToken>((a, ct) => auctionCallback=a).ReturnsAsync(1);

            var _command = CreateValidCommand() with { StartDate=now.AddMinutes(-1) };
            using (_command.image)
            {
                var result = await _handler.Handle(_command, CancellationToken.None);

                Assert.Equal(1, result);

                _mockAuctionsRepository.Verify(x => x.AddAsync(It.IsAny<Auction>(), It.IsAny<CancellationToken>()),Times.Once);
                Assert.NotNull(auctionCallback);
                Assert.Equal(StatusAuction.Active, auctionCallback.Status);
            }
        }
        [Fact]
        public async Task Handle_AddAuctionFailed_ThrowDbUpdateException()
        {
            var now = DateTime.UtcNow;
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var url = "/uploads/subastas/image.jpeg";

            _mockCurrentUserService.Setup(x => x.Uid).Returns(uid);
            _mockUserRepository.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _mockImageStorageService.Setup(x => x.SaveAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(url);
            _mockAuctionsRepository.Setup(x => x.AddAsync(It.IsAny<Auction>(), It.IsAny<CancellationToken>())).ThrowsAsync(new DbUpdateException("Error al agregar la subasta a la base de datos"));
            var _command = CreateValidCommand();
            using (_command.image)
            {
                var result = ()=> _handler.Handle(_command, CancellationToken.None);
                await Assert.ThrowsAsync<DbUpdateException>(result);
                _mockAuctionsRepository.Verify(x => x.AddAsync(It.IsAny<Auction>(), It.IsAny<CancellationToken>()), Times.Once);
                _mockAuditService.Verify(x => x.LogAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<object>(), It.IsAny<CancellationToken>()), Times.Never);

            }
        }
    }
}