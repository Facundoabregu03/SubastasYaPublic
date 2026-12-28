using Application.Common.Exceptions;
using Application.Features.Auctions.Commands;
using Application.Interfaces;
using Domain.Constants;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Auctions.Handlers
{
    public class ActivateAuctionsHandler: IRequestHandler<ActivateAuctionCommand>
    {
        private readonly IAuctionsRepository _auctionsRepository;
        private readonly IAuditService _auditService;
        private readonly ILogger<ActivateAuctionsHandler> _logger;
        public ActivateAuctionsHandler(IAuctionsRepository auctionsRepository,
         IAuditService auditService, ILogger<ActivateAuctionsHandler> logger)
        {
            _auctionsRepository = auctionsRepository;
            _auditService = auditService;
            _logger= logger;
        }
        public async Task Handle(ActivateAuctionCommand command, CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            var auction =await _auctionsRepository.GetByIdAsync(command.AuctionId, ct);
            if (auction is null) throw new NotFoundException("Subasta no encontrada");

            if (auction.Status!= StatusAuction.Schedule) return;
            await _auctionsRepository.ActivateAuctionsAsync(auction, ct);
            await _auditService.LogAsync(EntityLogs.Auction, auction.Id, ActionLog.ActiveAuction, null, new { StartDate = auction.StartDate, Amount =auction.CurrentPrice  }, ct);
            _logger.LogInformation("Subasta activada. Identificador de subasta: {AuctionId}. Hora de activacion: {Now}",
             auction.Id,now);
        }
    }
}
