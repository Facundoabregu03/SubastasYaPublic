using Application.DTOs.Auction;
using Application.Features.Auctions.Queries;
using Application.Interfaces;
using AutoMapper;
using MediatR;


namespace Application.Features.Auctions.Handlers
{
    public class GetAuctionsForHomeHandler: IRequestHandler<GetAuctionsForHomeQuery, List<AuctionDto?>>
    {
        private readonly IAuctionsRepository _auctionsRepository;
        private readonly IMapper _mapper;

        public GetAuctionsForHomeHandler(IAuctionsRepository auctionsRepository, IMapper mapper)
        {
            _auctionsRepository=auctionsRepository;
            _mapper=mapper;
        }
        public async Task<List<AuctionDto?>> Handle(GetAuctionsForHomeQuery query, CancellationToken ct)
        {
            var auctions= await _auctionsRepository.GetAuctionsForHomeAsync(ct);

            return _mapper.Map<List<AuctionDto?>>(auctions);
        }
    }
}
