using Application.Common.Exceptions;
using Application.Features.Auctions.Commands;
using Application.Interfaces;
using Domain.Constants;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.Features.Auctions.Handlers
{
    internal class UpdateAuctionHandler : IRequestHandler<UpdateAuctionCommand, int>
    {
        private readonly IAuctionsRepository _auctionRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<UpdateAuctionHandler> _logger;
        public UpdateAuctionHandler(IAuctionsRepository auctionsRepository, IUserRepository userRepository, ICurrentUserService currentUserService, ILogger<UpdateAuctionHandler> logger)
        {
            _auctionRepository=auctionsRepository;
            _currentUserService=currentUserService;
            _userRepository=userRepository;
            _logger= logger;
        }
        public async Task<int> Handle(UpdateAuctionCommand command, CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            var uid = _currentUserService.Uid;
            if (uid == null) { throw new UnauthorizedException("Usuario no esta autorizado"); }

            var user = await _userRepository.GetByUidAsync(uid.Value, ct);
            if (user is null) { throw new NotFoundException("No se encontro Usuario"); }

            var auction = await _auctionRepository.GetByIdAsync(command.AuctionId, ct);
            if (auction is null) { throw new NotFoundException("No se encontro Subasta"); }

            if (auction.SellerId!=user.Id) { throw new ForbiddenException($"No esta permitida esta operacion para el usuario: {user.Username}"); }

            if(auction.Status!= StatusAuction.Schedule) { throw new ConflictException($"Las subastas solo se modifican antes de que empiecen"); }
            auction.Title = command.Title ?? auction.Title;
            auction.Description = command.Description ?? auction.Description;
            auction.BasePrice = command.BasePrice ?? auction.BasePrice;
            auction.MinimumIncrement = command.MinimumIncrement ?? auction.MinimumIncrement;
            auction.StartDate =command.StartDate ?? auction.StartDate;
            auction.FinishDate = command.FinishDate?? auction.FinishDate;
            auction.Status = now >= auction.StartDate ? StatusAuction.Active : StatusAuction.Schedule;
            auction.CurrentPrice= auction.BasePrice;

            var result = await _auctionRepository.UpdateAsync(auction, ct);
            _logger.LogInformation("Subasta modificada correctamente. identificador de subasta: {Auctionid}. Identificador del vendedor: {SellerId}. Fecha de modificacion: {UpdatedAt}", auction.Id, user.Id, now);
            return result;
        }
    }
}
