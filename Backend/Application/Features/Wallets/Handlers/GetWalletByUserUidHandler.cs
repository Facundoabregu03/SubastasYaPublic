using Application.Common.Exceptions;
using Application.DTOs.Wallet;
using Application.Features.Wallets.Queries;
using Application.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.Features.Wallets.Handlers
{
    internal class GetWalletByUserUidHandler:IRequestHandler<GetWalletByUserUidQuery, WalletDto?>
    {
        private readonly IWalletRepository _walletRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMapper _mapper;

        public GetWalletByUserUidHandler(IWalletRepository walletRepository, ICurrentUserService currentUserService, IMapper mapper)
        {
            _walletRepository= walletRepository;
            _currentUserService= currentUserService;
            _mapper= mapper;
        }
        public async Task<WalletDto?> Handle(GetWalletByUserUidQuery query, CancellationToken ct)
        {
            var uid = _currentUserService.Uid;
            if (uid == null) { throw new UnauthorizedException("Usuario no esta autorizado"); }

            var wallet = await _walletRepository.GetWalletByUserUid(uid.Value, ct);
            if (wallet is null) throw new NotFoundException("No se encontro la billetera");

            return _mapper.Map<WalletDto?>(wallet);
        }
    }
}
