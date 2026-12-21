using Application.Common.Exceptions;
using Application.Features.Auctions.Commands;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using MediatR;


namespace Application.Features.Auctions.Handlers
{
    public class CreateAuctionHandler:IRequestHandler<CreateAuctionCommand, int>
    {
        private readonly IAuctionsRepository _auctionsRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IImageStorageService _imageStorageService;
        private readonly IAuditService _auditService;
        public CreateAuctionHandler(IAuctionsRepository auctionsRepository, IUserRepository userRepository,
            ICurrentUserService currentUserService, IImageStorageService imageStorageService, IAuditService auditService)
        {
            _auctionsRepository=auctionsRepository;
            _currentUserService=currentUserService;
            _userRepository=userRepository;
            _imageStorageService=imageStorageService;
            _auditService=auditService;
        }
        public async Task<int> Handle(CreateAuctionCommand command, CancellationToken ct)
        {
            var uid = _currentUserService.Uid;
            if (uid == null) { throw new UnauthorizedException("Usuario no esta autorizado"); }

            var user = await _userRepository.GetByUidAsync(uid.Value, ct);
            if (user is null) { throw new NotFoundException("No se encontro Usuario"); }

            var imageUrl = await _imageStorageService.SaveAsync(command.image!, command.filename!, command.contentType!, ct);
           

            var subasta = new Auction 
            {
                Seller= user,
                Title= command.Title,
                Description= command.Description,
                ImageUrl=imageUrl,
                BasePrice= command.BasePrice,
                MinimumIncrement= command.MinimumIncrement,
                StartDate= command.StartDate,
                FinishDate=command.FinishDate,
                Status= DateTime.UtcNow >= command.StartDate ? StatusAuction.Active : StatusAuction.Schedule,
                CategoryId = command.CategoryId,
                CurrentPrice = command.BasePrice
            };
                var result = await _auctionsRepository.AddAsync(subasta, ct);
                await _auditService.LogAsync(EntityLogs.Auction, subasta.Id, ActionLog.ScheduledAuction, user.Id, new { Seller = user.Id, Amount = subasta.CurrentPrice }, ct);
                return result;
        }
    }
}
