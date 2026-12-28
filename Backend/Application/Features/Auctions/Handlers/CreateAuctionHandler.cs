using Application.Common.Exceptions;
using Application.Features.Auctions.Commands;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.Features.Auctions.Handlers
{
    public class CreateAuctionHandler:IRequestHandler<CreateAuctionCommand, int>
    {
        private readonly IAuctionsRepository _auctionsRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IImageStorageService _imageStorageService;
        private readonly IAuditService _auditService;
        private readonly ILogger<CreateAuctionHandler> _logger;
        public CreateAuctionHandler(IAuctionsRepository auctionsRepository, IUserRepository userRepository,
            ICurrentUserService currentUserService, IImageStorageService imageStorageService,
             IAuditService auditService, ILogger<CreateAuctionHandler> logger)
        {
            _auctionsRepository=auctionsRepository;
            _currentUserService=currentUserService;
            _userRepository=userRepository;
            _imageStorageService=imageStorageService;
            _auditService=auditService;
            _logger=logger;
        }
        public async Task<int> Handle(CreateAuctionCommand command, CancellationToken ct)
        {
            var now= DateTime.UtcNow;
            var uid = _currentUserService.Uid;
            if (uid == null) { throw new UnauthorizedException("Usuario no esta autorizado"); }

            var user = await _userRepository.GetByUidAsync(uid.Value, ct);
            if (user is null) { throw new NotFoundException("No se encontro Usuario"); }

            var imageUrl = await _imageStorageService.SaveAsync(command.image!, command.filename!, command.contentType!, ct);
           

            var auction = new Auction 
            {
                Seller= user,
                Title= command.Title,
                Description= command.Description,
                ImageUrl=imageUrl,
                BasePrice= command.BasePrice,
                MinimumIncrement= command.MinimumIncrement,
                StartDate= command.StartDate,
                FinishDate=command.FinishDate,
                Status= now >= command.StartDate ? StatusAuction.Active : StatusAuction.Schedule,
                CategoryId = command.CategoryId,
                CurrentPrice = command.BasePrice
            };
                var result = await _auctionsRepository.AddAsync(auction, ct);
                await _auditService.LogAsync(EntityLogs.Auction, auction.Id, ActionLog.ScheduledAuction, user.Id, new { Seller = user.Id, Amount = auction.CurrentPrice }, ct);
                _logger.LogInformation("Subasta creada correctamente. Identificador de subasta:{AuctionId}. Identificador de usuario: {UserId}. Fecha de creacion: {CreatedAt}",auction.Id, user.Id, now);
                return result;
        }
    }
}
