using Application.Common.Exceptions;
using Application.Features.Wallets.Commands;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using MediatR;
using System.Text.Json;

namespace Application.Features.Wallets.Handlers
{
    public class DepositMoneyHandler : IRequestHandler<DepositMoneyCommand>
    {
        private readonly IWalletRepository _walletRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IUserRepository _userRepository;

        public DepositMoneyHandler(IWalletRepository walletRepository, ICurrentUserService currentUserService, IUserRepository userRepository)
        {
            _walletRepository=walletRepository;
            _currentUserService=currentUserService;
            _userRepository=userRepository;
        }
        public async Task Handle(DepositMoneyCommand command, CancellationToken ct)
        {
            var uid = _currentUserService.Uid;
            if (uid is null) throw new UnauthorizedException("Este usuario no esta autorizado para ver su billetera.");
            var user = await _userRepository.GetByUidAsync(uid.Value, ct);
            if (user is null) throw new NotFoundException("No se encontro al usuario.");


            var wallet = await _walletRepository.GetWalletByUserUid(uid.Value, ct);
            if (wallet is null) throw new NotFoundException("No se encontro la billetera del usuario.");

            wallet.BalanceTotal+= command.Amount;

            var transaction = new TransactionLedger
            {
                WalletId= wallet.Id,
                Type = TypeTransaction.Deposit,
                Amount = command.Amount,
                TransactionDate = DateTime.UtcNow
            };
            var auditory = new AuditLog
            {
                Entity= EntityLogs.Wallet,
                EntityId = wallet.Id,
                Action= ActionLog.BalanceCreditedByDeposit,
                UserId= user.Id,
                Detail= JsonSerializer.Serialize(new { Amount = command.Amount }),
                AuditDate= DateTime.UtcNow
            };
            await _walletRepository.DepositMoneyAsync(wallet, transaction, auditory, ct);
        }
    }
}
