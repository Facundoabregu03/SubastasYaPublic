using Application.Common.Exceptions;
using Application.DTOs.Auction;
using Application.Features.Auctions.Queries;
using Application.Interfaces;
using AutoMapper;
using MediatR;


namespace Application.Features.Auctions.Handlers
{
    public class GetAllAuctionsHandler:IRequestHandler<GetAllAuctionsQuery, ICollection<AuctionDto?>>
    {
        private readonly IAuctionsRepository _auctionsRepository;
        private readonly IMapper _mapper;
    public GetAllAuctionsHandler(IAuctionsRepository auctionsRepository, IMapper mapper)
    {
        _auctionsRepository=auctionsRepository;
            _mapper=mapper;
    }
    public async Task<ICollection<AuctionDto?>> Handle(GetAllAuctionsQuery command, CancellationToken ct)
    {
            var auctions = await _auctionsRepository.GetAllAsync(ct);
            return auctions != null ? _mapper.Map<ICollection<AuctionDto?>>(auctions) : throw new NotFoundException("No se encontro resultados");
    }
}
}
