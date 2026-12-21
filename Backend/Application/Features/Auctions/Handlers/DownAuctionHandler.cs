using Application.Common.Exceptions;
using Application.Features.Auctions.Commands;
using Application.Interfaces;
using MediatR;


namespace Application.Features.Auctions .Handlers
{
    public class DownAuctionHandler : IRequestHandler<DownAuctionCommand, int>
    {
        private readonly IAuctionsRepository _auctionsRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUserService _currentUserService;
        public DownAuctionHandler(IAuctionsRepository auctionRepository, IUserRepository userRepository, ICurrentUserService currentUserService)
        {
            _auctionsRepository=auctionRepository;
            _currentUserService=currentUserService;
            _userRepository=userRepository;
        }
        public async Task<int> Handle(DownAuctionCommand query, CancellationToken ct)
        {
            var uid = _currentUserService.Uid;
            if (uid == null) { throw new UnauthorizedException("Usuario no esta autorizado"); }

            var user = await _userRepository.GetByUidAsync(uid.Value, ct);
            if (user is null) { throw new NotFoundException("No se encontro Usuario"); }

            var auction = await _auctionsRepository.GetByIdAsync(query.AuctionId, ct);
            if(auction is null) { throw new NotFoundException("No se encontro Subasta"); }

            if(auction.SellerId!=user.Id) { throw new ForbiddenException($"No esta permitida esta operacion para el usuario: {user.Username}"); }

            var result = await _auctionsRepository.DownAuctionAsync(auction, ct);
            return result;
        }
    }
}
