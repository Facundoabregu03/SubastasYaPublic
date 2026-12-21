using Application.Common.Exceptions;
using Application.DTOs.Wallet;
using Application.Features.Wallets.Queries;
using Application.Interfaces;
using AutoMapper;
using MediatR;


namespace Application.Features.Wallets.Handlers
{
    public class GetTransactionsByUserUidHandler : IRequestHandler<GetTransactionsByUserUidQuery, List<TransactionLedgerDto>>
    {
        private readonly IWalletRepository _walletRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMapper _mapper;

        public GetTransactionsByUserUidHandler(IWalletRepository walletRepository, ICurrentUserService currentUserService, IMapper mapper)
        {
            _walletRepository = walletRepository;
            _currentUserService = currentUserService;
            _mapper = mapper;
        }
        public async Task<List<TransactionLedgerDto>> Handle(GetTransactionsByUserUidQuery query, CancellationToken ct)
        {
            var uid = _currentUserService.Uid;
            if (uid is null) throw new UnauthorizedException("Este usuario no esta autorizado para ver su billetera.");

            var wallet = await _walletRepository.GetWalletByUserUid(uid.Value, ct);
            if (wallet is null) throw new NotFoundException("No se encontro la billetera del usuario.");

            var transactions = await _walletRepository.GetTransactionsAsync(wallet.Id, ct);

            return _mapper.Map<List<TransactionLedgerDto>>(transactions);

        }
    }
}
