using Application.Common.Exceptions;
using Application.DTOs.Bid;
using Application.Interfaces;
using AutoMapper;
using MediatR;


namespace Application.Features.Bids.Queries
{
    public class GetBidsByAuctionIdHandler : IRequestHandler<GetBidsByAuctionIdQuery, List<BidDto>>
    {
        private readonly IBidRepository _bidRepository;
        private readonly IAuctionsRepository _auctionsRepository;
        private readonly IMapper _mapper;
        public GetBidsByAuctionIdHandler(IBidRepository bidRepository, IAuctionsRepository auctionsRepository, IMapper mapper)
        {
            _bidRepository = bidRepository;
            _auctionsRepository=auctionsRepository;
            _mapper = mapper;
        }
        public async Task<List<BidDto>> Handle(GetBidsByAuctionIdQuery query, CancellationToken ct) 
        {
            var auction = await _auctionsRepository.GetByIdAsync(query.AuctionId, ct);
            if (auction is null) throw new NotFoundException("No se encontro la subasta");

            var bids = await _bidRepository.GetBidsByAuctionId(query.AuctionId, ct);

            return _mapper.Map<List<BidDto>>(bids);
        }
    }
}
