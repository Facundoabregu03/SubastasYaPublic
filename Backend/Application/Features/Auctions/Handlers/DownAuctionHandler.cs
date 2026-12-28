using Application.Common.Exceptions;
using Application.Features.Auctions.Commands;
using Application.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.Features.Auctions .Handlers
{
    public class DownAuctionHandler : IRequestHandler<DownAuctionCommand, int>
    {
        private readonly IAuctionsRepository _auctionsRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<DownAuctionHandler> _logger;
        public DownAuctionHandler(IAuctionsRepository auctionRepository, IUserRepository userRepository,
         ICurrentUserService currentUserService, ILogger<DownAuctionHandler> logger)
        {
            _auctionsRepository=auctionRepository;
            _currentUserService=currentUserService;
            _userRepository=userRepository;
            _logger=logger;
        }
        public async Task<int> Handle(DownAuctionCommand query, CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            var uid = _currentUserService.Uid;
            if (uid == null) { throw new UnauthorizedException("Usuario no esta autorizado"); }

            var user = await _userRepository.GetByUidAsync(uid.Value, ct);
            if (user is null) { throw new NotFoundException("No se encontro Usuario"); }

            var auction = await _auctionsRepository.GetByIdAsync(query.AuctionId, ct);
            if(auction is null) { throw new NotFoundException("No se encontro Subasta"); }

            if(auction.SellerId!=user.Id) { throw new ForbiddenException($"No esta permitida esta operacion para el usuario: {user.Username}"); }

            var result = await _auctionsRepository.DownAuctionAsync(auction, ct);
            _logger.LogInformation("Subasta finalizada. Identificador de subasta: {AuctionId}. Fecha de finalización: {now}.", auction.Id, now);

            return result;
        }
    }
}
