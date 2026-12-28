using Application.Common.Exceptions;
using Application.Features.Auctions.Commands;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Auctions.Handlers
{
    public class FinishAuctionHandler : IRequestHandler<FinishAuctionCommand>
    {
        private readonly IAuctionsRepository _auctionsRepository;
        private readonly IWalletRepository _walletRepository;
        private readonly IAuditService _auditService;
        private readonly INotificationService _notificationService;
        private readonly IBidRepository _bidRepository;
        private readonly INotifierRealTime _notifierRealTime;
        private readonly ILogger<FinishAuctionHandler> _logger;
        public FinishAuctionHandler(IAuctionsRepository auctionsRepository, IWalletRepository walletRepository, IAuditService auditService,
         INotificationService notificationService, IBidRepository bidRepository, INotifierRealTime notifierRealTime, ILogger<FinishAuctionHandler> logger)
        {
            _auctionsRepository= auctionsRepository;
            _walletRepository= walletRepository;
            _auditService=auditService;
            _notificationService= notificationService;
            _bidRepository= bidRepository;
            _notifierRealTime= notifierRealTime;
            _logger=logger;
        }
        public async Task Handle(FinishAuctionCommand command, CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            var auction = await _auctionsRepository.GetByIdAsync(command.AuctionId, ct);
            if (auction is null) throw new NotFoundException("No se encontro subasta.");

            if (auction.Status != StatusAuction.Active) return;

            if (auction.CurrentLeaderId is null)
            {
                await _auctionsRepository.SetDesertAuctionAsync(auction, ct);
                await _auditService.LogAsync(EntityLogs.Auction, auction.Id, ActionLog.AuctionDesert, null, new { StartDate = auction.StartDate, FinishDate = auction.FinishDate }, ct);
                await _notifierRealTime.NotifyAuctionFinished(auction.Id, ct);
                var notificationAuctionDesert = new Notification
                {
                    Title = "Subasta Desierta",
                    Message = $"La subasta {auction.Title} ha finalizado sin ofertas.",
                    Type =TypeNotifications.AuctionDesert,
                    AuctionId = auction.Id
                };
                await _notificationService.CreatedAndSendAsync(notificationAuctionDesert, auction.SellerId, ct);
                _logger.LogInformation("Subasta desierta. Identificador de subasta:{AuctionId}. Identificador de vendedor: {SellerId}. Fecha de finalización: {FinishedAt}",auction.Id, auction.SellerId,now);
                return;
            }

            var buyer = await _walletRepository.GetWalletByUserId(auction.CurrentLeaderId.Value, ct);
            if (buyer is null) throw new NotFoundException("No se encontro la billetera del ganador de la subasta");

            var seller = await _walletRepository.GetWalletByUserId(auction.SellerId, ct);
            if (seller is null) throw new NotFoundException("No se encontro la billetera del vendedor de la subasta");

            var amount = auction.CurrentPrice!;

            auction.Status= StatusAuction.Finished;
            buyer.BalanceTotal -= amount;
            buyer.BalanceHeld -= amount;
            seller.BalanceTotal += amount;

            var sale = new Sale
            {
                AuctionId = auction.Id,
                SellerId = seller.UserId,
                BuyerId = buyer.UserId,
                SaleDate= now,
                Amount = amount
            };

            var transactions = new List<TransactionLedger>
            {
                new TransactionLedger
                {
                    WalletId = seller.Id,
                    Type = TypeTransaction.Charge,
                    Amount = amount,
                    TransactionDate = now,
                    AuctionId = auction.Id
                },
                new TransactionLedger
                {
                    WalletId = buyer.Id,
                    Type = TypeTransaction.Pay,
                    Amount = amount,
                    TransactionDate = now,
                    AuctionId = auction.Id
                }
            };

            await _auctionsRepository.FinishAuctionAsync(auction, buyer, seller, sale, transactions, ct);
            await _auditService.LogAsync(EntityLogs.Auction, auction.Id, ActionLog.FinishedAuction, null, new { Buyer = buyer.Id, Amount = amount }, ct);
            await _auditService.LogAsync(EntityLogs.Wallet, seller.Id, ActionLog.BalanceCreditBySale, auction.SellerId, new { FinishDate = auction.FinishDate, Auction = auction.Id }, ct);
            _logger.LogInformation("Subasta finalizada correctamente. Identificador de subasta: {AuctionId}. Identificador del ganador: {BuyerId}. Identificador del vendedor: {SellerId}. Monto final de la subasta: {Amount}. Fecha de la venta: {DateSale}", auction.Id, buyer.Id, seller.Id, amount, now);
            await _notifierRealTime.NotifyAuctionFinished(auction.Id, ct);
            var notificationFinished = new Notification
            {
                Title = "Subasta finalizada",
                Message = $"La subasta {auction.Title} ha finalizado y el comprador es el usuario {buyer.UserId}",
                Type = TypeNotifications.AuctionAwarded,
                AuctionId = auction.Id
            };
            await _notificationService.CreatedAndSendAsync(notificationFinished, auction.SellerId, ct);
            if (auction.CurrentLeaderId is not null)
            {
                var notificationFinishedForWinner = new Notification
            {
                Title = "Subasta finalizada",
                Message = $"La subasta {auction.Id} ha finalizado y fuiste el ganador",
                Type = TypeNotifications.AuctionFinishedWin,
                AuctionId = auction.Id
            };
            await _notificationService.CreatedAndSendAsync(notificationFinishedForWinner, auction.CurrentLeaderId.Value, ct);

            }
            
            var listOfClientsToNotify = await _bidRepository.GetIdByUserParticipatedInAuctions(auction.Id, ct);
                foreach (var userId in listOfClientsToNotify)
                {
                    if (userId == auction.CurrentLeaderId)
                    {
                    continue;
                    }
                    else
                    {
                        var notificationFinishedForParticipants = new Notification
                        {
                            Title = "Subasta finalizada",
                            Message = $"La subasta {auction.Id} ha finalizado y no fuiste el ganador",
                            Type = TypeNotifications.AuctionFinishedLoss,
                            AuctionId = auction.Id
                        };
                        await _notificationService.CreatedAndSendAsync(notificationFinishedForParticipants, userId, ct);
                    }

                }
            }
        }
    }
