using Application.Common.Exceptions;
using Application.DTOs.Auction;
using Application.Features.Auctions.Queries;
using Application.Interfaces;
using AutoMapper;
using MediatR;


namespace Application.Features.Auctions.Handlers
{
    public class GetAuctionsByUserHandler: IRequestHandler<GetAuctionsByUserQuery, List<AuctionDto>>
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IAuctionsRepository _auctionsRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public GetAuctionsByUserHandler(ICurrentUserService currentUserService, IAuctionsRepository auctionsRepository, IUserRepository userRepository, IMapper mapper)
        {
            _currentUserService=currentUserService;
            _auctionsRepository=auctionsRepository;
            _userRepository=userRepository;
            _mapper=mapper;
        }
        public async Task<List<AuctionDto>> Handle(GetAuctionsByUserQuery query, CancellationToken ct)
        {
            var uid = _currentUserService.Uid;
            if (uid is null) throw new UnauthorizedException("Usuario no autorizado");

            var user = await _userRepository.GetByUidAsync(uid.Value, ct);
            if (user is null) throw new NotFoundException("No se encontro datos del usuario");
            var result = await _auctionsRepository.GetAuctionsByUserIdAsync(user.Id, ct);
            
            var auctions=_mapper.Map<List<AuctionDto>>(result);
            foreach (var auction in auctions)
            {
                auction.IsMine = true;
            }
            return auctions;
        }
    }
}
