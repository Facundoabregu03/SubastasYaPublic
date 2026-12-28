using Application.Common.Exceptions;
using Application.Features.Wallets.Commands;
using Application.Features.Wallets.Handlers;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;

namespace SubastasYa.UnitTest.Wallets.DepositMoneyTest
{
    public class DepositMoneyTestHandler
    {
        private readonly Mock<ICurrentUserService> _currentUserServiceMock = new Mock<ICurrentUserService>();
        private readonly Mock<IWalletRepository> _walletRepositoryMock = new Mock<IWalletRepository>();
        private readonly Mock<IUserRepository> _userRepositoryMock = new Mock<IUserRepository>();
        private readonly Mock<ILogger<DepositMoneyHandler>> _loggerMock = new Mock<ILogger<DepositMoneyHandler>>();
        private readonly DepositMoneyHandler _handler;
        private readonly DepositMoneyCommand _command = new DepositMoneyCommand(100m);
        public DepositMoneyTestHandler()
        {
            _handler = new DepositMoneyHandler(_walletRepositoryMock.Object, _currentUserServiceMock.Object,
                 _userRepositoryMock.Object, _loggerMock.Object);
        }
        [Fact]
        public async Task Handle_UserUnauthorized_ThrowUnauthorizedException()
        {
            _currentUserServiceMock.Setup(x => x.Uid).Returns((Guid?)null);

            var act = () => _handler.Handle(_command, CancellationToken.None);

            await Assert.ThrowsAsync<UnauthorizedException>(act);
            _currentUserServiceMock.VerifyGet(x => x.Uid, Times.Once);

        }
        [Fact]
        public async Task Handle_UserNotExits_ThrowNotFoundException()
        {
            var uid = Guid.NewGuid();

            _currentUserServiceMock.Setup(x => x.Uid).Returns(uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

            var act = () => _handler.Handle(_command, CancellationToken.None);
            await Assert.ThrowsAsync<NotFoundException>(act);

            _userRepositoryMock.Verify(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>()), Times.Once);
            _walletRepositoryMock.Verify(x => x.GetWalletByUserUid(uid, It.IsAny<CancellationToken>()), Times.Never);

        }
        [Fact]
        public async Task Handle_WalletNotExits_ThrowNotFoundException()
        {
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            _currentUserServiceMock.Setup(x => x.Uid).Returns(uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>())).ReturnsAsync((Wallet?)null);


            var act = () => _handler.Handle(_command, CancellationToken.None);
            await Assert.ThrowsAsync<NotFoundException>(act);

            _walletRepositoryMock.Verify(x => x.GetWalletByUserUid(uid, It.IsAny<CancellationToken>()), Times.Once);

        }
        [Fact]
        public async Task Handle_DepositMoneyWithExit()
        {
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var wallet = new Wallet { Id=1,UserId=user.Id,BalanceTotal=100, BalanceHeld=0 };

            var initialBalance = 100m;
            _currentUserServiceMock.Setup(x => x.Uid).Returns(uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>())).ReturnsAsync(wallet);


            await _handler.Handle(_command, CancellationToken.None);

            Assert.Equal((_command.Amount+initialBalance), wallet.BalanceTotal);

            _walletRepositoryMock.Verify(x => x.DepositMoneyAsync(wallet,
                It.Is<TransactionLedger>(t => t.Type==TypeTransaction.Deposit && t.WalletId==wallet.Id && t.Amount==_command.Amount),
                It.Is<AuditLog>(a => a.Entity == EntityLogs.Wallet && a.EntityId==wallet.Id && a.Action == ActionLog.BalanceCreditedByDeposit && a.UserId == user.Id),
                It.IsAny<CancellationToken>()), Times.Once);
        }
        [Fact]
        public async Task Handle_DepositMoneyPersistenceFails_ThrowException()
        {
            var uid = Guid.NewGuid();
            var user = new User { Id=1, Uid=uid };
            var wallet = new Wallet { Id=1, UserId=user.Id, BalanceTotal=100, BalanceHeld=0 };

            _currentUserServiceMock.Setup(x => x.Uid).Returns(uid);
            _userRepositoryMock.Setup(x => x.GetByUidAsync(uid, It.IsAny<CancellationToken>())).ReturnsAsync(user);
            _walletRepositoryMock.Setup(x => x.GetWalletByUserUid(user.Uid, It.IsAny<CancellationToken>())).ReturnsAsync(wallet);
            _walletRepositoryMock.Setup(x => x.DepositMoneyAsync(wallet, It.IsAny<TransactionLedger>(), It.IsAny<AuditLog>(), It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("Database Error"));


            var act = () =>_handler.Handle(_command, CancellationToken.None);

            await Assert.ThrowsAsync<Exception>(act);

            _walletRepositoryMock.Verify(x => x.DepositMoneyAsync(It.IsAny<Wallet>(),It.IsAny<TransactionLedger>(),It.IsAny<AuditLog>(),It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
