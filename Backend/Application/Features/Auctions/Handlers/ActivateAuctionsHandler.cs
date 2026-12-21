using Application.Common.Exceptions;
using Application.Features.Auctions.Commands;
using Application.Interfaces;
using Domain.Constants;
using MediatR;

namespace Application.Features.Auctions.Handlers
{
    public class ActivateAuctionsHandler: IRequestHandler<ActivateAuctionCommand>
    {
        private readonly IAuctionsRepository _auctionsRepository;
        private readonly IAuditService _auditService;
        public ActivateAuctionsHandler(IAuctionsRepository auctionsRepository, IAuditService auditService)
        {
            _auctionsRepository = auctionsRepository;
            _auditService = auditService;
        }
        public async Task Handle(ActivateAuctionCommand command, CancellationToken ct)
        {
            var auction =await _auctionsRepository.GetByIdAsync(command.AuctionId, ct);
            if (auction is null) throw new NotFoundException("Subasta no encontrada");

            if (auction.Status!= StatusAuction.Schedule) return;


                await _auctionsRepository.ActivateAuctionsAsync(auction, ct);
                await _auditService.LogAsync(EntityLogs.Auction, auction.Id, ActionLog.ActiveAuction, null, new { StartDate = auction.StartDate, Amount =auction.CurrentPrice  }, ct);
        }
    }
}
