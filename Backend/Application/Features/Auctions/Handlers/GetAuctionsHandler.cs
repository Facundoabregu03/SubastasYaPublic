using Application.DTOs.Auction;
using Application.Features.Auctions.Queries;
using Application.Interfaces;
using AutoMapper;
using MediatR;


namespace Application.Features.Auctions.Handlers
{
    public class GetAuctionsHandler : IRequestHandler<GetAuctionsQuery, PagedResult<AuctionCardFilterModel>>
    {
        private readonly IAuctionsRepository _auctionsRepository;
        private readonly IMapper _mapper;
        public GetAuctionsHandler(IAuctionsRepository auctionsRepository, IMapper mapper)
        {
            _auctionsRepository= auctionsRepository;
            _mapper=mapper;
        }
        public async Task<PagedResult<AuctionCardFilterModel>> Handle(GetAuctionsQuery query, CancellationToken ct)
        {
            var (items, totalCount)= await _auctionsRepository.GetApplyFilterAsync(
                query.Title,
                query.Status,
                query.CategoryId,
                query.MinPrice,
                query.MaxPrice,
                query.Order,
                query.Page,
                query.PageSize,
                ct);

            var dtos= _mapper.Map<List<AuctionCardFilterModel>>(items);
            return new PagedResult<AuctionCardFilterModel>(dtos, totalCount, query.Page, query.PageSize);
        }
    }
}
