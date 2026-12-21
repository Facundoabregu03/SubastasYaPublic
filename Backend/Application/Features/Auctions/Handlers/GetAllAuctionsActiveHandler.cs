using Application.Common.Exceptions;
using Application.DTOs.Auction;
using Application.Features.Auctions.Queries;
using Application.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.Features.Auctions.Handlers
{
    public class GetAllAuctionsActiveHandler : IRequestHandler<GetAllAuctionsActiveQuery, ICollection<AuctionDto?>>
    {
        private readonly IAuctionsRepository _auctionsRepository;
        private readonly IMapper _mapper;

        public GetAllAuctionsActiveHandler(IAuctionsRepository auctionsRepository, IMapper mapper)
        {
            _auctionsRepository=auctionsRepository;
            _mapper=mapper;
        }
        public async Task<ICollection<AuctionDto?>> Handle(GetAllAuctionsActiveQuery command, CancellationToken ct)
        {
            var auctions = await _auctionsRepository.GetAllAuctionsActiveAsync(ct);
            return auctions != null ? _mapper.Map<ICollection<AuctionDto?>>(auctions) : throw new NotFoundException("No se encontro resultados");
        }
    }
}
