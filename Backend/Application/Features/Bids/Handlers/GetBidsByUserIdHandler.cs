using Application.Common.Exceptions;
using Application.DTOs.Bid;
using Application.Features.Bids.Queries;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using MediatR;

namespace Application.Features.Bids.Handlers
{
    public class GetBidsByUserIdHandler: IRequestHandler<GetBidsByUserIdQuery, List<BidTrackingDto>>
    {
        private readonly IBidRepository _bidRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUserService _currentUserService;
        public GetBidsByUserIdHandler(IBidRepository bidRepository,
            IUserRepository userRepository, ICurrentUserService currentUserService)
        {
            _bidRepository = bidRepository;
            _userRepository=userRepository;
            _currentUserService=currentUserService;
        }
        public async Task<List<BidTrackingDto>> Handle(GetBidsByUserIdQuery query, CancellationToken ct)
        {
            var uid= _currentUserService.Uid;
            if(uid is null) throw new UnauthorizedException("Usuario no autorizado");  
            var user = await _userRepository.GetByUidAsync(uid.Value, ct);
            if (user is null) throw new NotFoundException("Usuario no encontrado");


            var bids = await _bidRepository.GetBidsByUserId(user.Id, ct);
            return bids.Select(p => new BidTrackingDto
            {
                Id = p.Id,
                BidDate= p.BidDate,
                Amount = p.Amount,
                AuctionId = p.AuctionId,
                AuctionTitle = p.Auction.Title,
                AuctionStatus = p.Auction.Status,
                AuctionImageUrl = p.Auction.ImageUrl,
                Result = CalculateResult(p.Auction, user.Id)
            }).ToList();
        }
        private static string CalculateResult(Auction s, int usuarioId)
        {
            var activa = s.Status== StatusAuction.Active;
            var lider = s.CurrentLeaderId == usuarioId;

            return(activa, lider) switch
            {
                (true, true) => "Liderando",
                (true, false) => "Superado",
                (false, true) => "Ganada",
                (false, false) => "Perdida"
            };
        }
    }
}
