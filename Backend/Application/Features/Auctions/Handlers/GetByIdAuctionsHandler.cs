using Application.Common.Exceptions;
using Application.DTOs.Auction;
using Application.Features.Auctions.Queries;
using Application.Interfaces;
using AutoMapper;
using MediatR;


namespace Application.Features.Auctions.Handlers
{
    public class GetByIdAuctionsHandler: IRequestHandler<GetByIdAuctionQuery, AuctionDto?>
    {
        private readonly IAuctionsRepository _auctionsRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUserService _currentService;
        private readonly IMapper _mapper;
        public GetByIdAuctionsHandler(IAuctionsRepository auctionsRepository, IMapper mapper, IUserRepository userRepository, ICurrentUserService currentService)
        {
            _auctionsRepository=auctionsRepository;
            _mapper=mapper;
            _userRepository=userRepository;
            _currentService=currentService;
        }
        public async Task<AuctionDto?> Handle(GetByIdAuctionQuery query, CancellationToken ct)
        {
            var uid = _currentService.Uid;
            var user = uid.HasValue ? await _userRepository.GetByUidAsync(uid.Value, ct): null;
            var auction = await _auctionsRepository.GetByIdAsync(query.AuctionId, ct);
            if (auction is null) throw new NotFoundException($"No se encontro Subasta con Id: {query.AuctionId}");

            var auctionDto = _mapper.Map<AuctionDto?>(auction);

            if (auctionDto is not null && user is not null && auction.SellerId==user.Id)
            {
                auctionDto.IsMine=true;
            }
            
            return auctionDto;
        }
    }
}
