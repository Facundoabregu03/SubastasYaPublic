using Application.Common.Exceptions;
using Application.DTOs.Bid;
using Application.Features.Bids.Commands;
using Application.Interfaces;
using Application.Services;
using Domain.Constants;
using Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.Features.Bids.Handlers
{
    public class CreateBidHandler : IRequestHandler<CreateBidCommand>
    {
        private readonly IBidRepository _bidRepository;
        private readonly IAuctionsRepository _auctionsRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IUserRepository _userRepository;
        private readonly IWalletRepository _walletRepository;
        private readonly IAuditService _auditService;
        private readonly INotifierRealTime _notifier;
        private readonly INotificationService _notificationService;
        private readonly ILogger<CreateBidHandler> _logger;

        public CreateBidHandler(IBidRepository bidRepository, ICurrentUserService currentUserService,
            IAuctionsRepository auctionsRepository, IUserRepository userRepository,
            IWalletRepository walletRepository, IAuditService auditService,
            INotifierRealTime notifier, INotificationService notificationService,
            ILogger<CreateBidHandler> logger)
        {
            _bidRepository = bidRepository;
            _currentUserService = currentUserService;
            _auctionsRepository = auctionsRepository;
            _userRepository = userRepository;
            _notificationService= notificationService;
            _walletRepository =walletRepository;
            _auditService = auditService;
            _notifier=notifier;
            _logger=logger;
        }
        public async Task Handle(CreateBidCommand command, CancellationToken ct)
        {
            var uid = _currentUserService.Uid;
            if (uid == null) 
            { throw new UnauthorizedException("Usuario no esta autorizado"); }

            var buyer = await _userRepository.GetByUidAsync(uid.Value, ct);
            if (buyer == null) { throw new NotFoundException("No se encontro usuario."); }

            var wallet = await _walletRepository.GetWalletByUserUid(uid.Value, ct);
            if (wallet is null) { throw new NotFoundException("No se encontro billetera del usuario"); }

            var auction = await _auctionsRepository.GetByIdAsync(command.AuctionId, ct);
            if (auction == null) throw new NotFoundException($"No se encontro la subasta con id:{command.AuctionId}");

            if (auction.Status!=StatusAuction.Active) {
                await _auditService.LogAsync(EntityLogs.Auction, auction.Id, ActionLog.BidRejectedForAuctionNotActive, buyer.Id, new { CurrentStatus = auction.Status }, ct);
                _logger.LogInformation("Puja rechazada por subasta inactiva. Identificador de subasta: {AuctionId}. Identificador de usuario: {UserId}",
                auction.Id, buyer.Id);
                throw new ConflictException("La subasta no esta activa");
            };

            if (auction.SellerId==buyer.Id) throw new ConflictException("El venderdor no puede pujar en su propia subasta");


            var lastBid = await _bidRepository.GetHighestBidByAuctionId(auction.Id, ct);
            var minAmout = lastBid == null ? auction.BasePrice : lastBid.Amount + auction.MinimumIncrement;

            if (lastBid is not null && lastBid.BuyerId== buyer.Id) throw new ConflictException("Ya tenes una puja ganadora en vigor.");

            if (command.Amount< minAmout)
            {
                _logger.LogInformation("Puja rechazada por monto insuficiente. Identificador de Subasta: {AuctionId}. Usuario Identificado: {UserId}. Monto requerido: {AmountRequired}.  Monto introducido: {AmountIntroduced}",
                auction.Id,buyer.Id,minAmout, command.Amount);
                await _auditService.LogAsync(EntityLogs.Auction, auction.Id, ActionLog.BidRejectedInsufficientAmount, buyer.Id, new { RequiredAmount = minAmout, Amount = command.Amount }, ct);
                throw new ConflictException($"El monto minimo para la subasta es de: {minAmout}");
            }
            var availableBalance = wallet.BalanceTotal - wallet.BalanceHeld;
            if (availableBalance< command.Amount)
            {
                _logger.LogInformation("Puja rechazada por no contar con el monto necesario para realizar la puja. Identificador de subasta: {AuctionId}. Identificador de usuario: {UserId}. Monto disponible de la billetera: {AmountAvailable}. Monto para pujar: {AmountBid}",
                auction.Id, buyer.Id, availableBalance, auction.CurrentPrice);
                await _auditService.LogAsync(EntityLogs.Wallet, wallet.Id, ActionLog.BidRejectedForInsufficientBalance, buyer.Id, new { Amount = command.Amount, AvailableAmount = availableBalance }, ct);
                throw new ConflictException("El usuario no cuenta con el saldo suficiente en su billetera");
            };

            var wallets = new List<Wallet>();
            var transactions = new List<TransactionLedger>();

            DateTime now = DateTime.UtcNow;
            if (lastBid is not null)
            {
                var previousBidder = await _walletRepository.GetWalletByUserId(lastBid.BuyerId, ct);
                if (previousBidder is null) throw new NotFoundException("No se encontro la billetera del usuario");
                previousBidder.BalanceHeld -= lastBid.Amount;

                transactions.Add(new TransactionLedger
                {
                    WalletId= previousBidder.Id,
                    Amount = lastBid.Amount,
                    Type = TypeTransaction.Release,
                    TransactionDate= now,
                    AuctionId = auction.Id
                });
                wallets.Add(previousBidder);
            }

            wallet.BalanceHeld += command.Amount;
            transactions.Add(new TransactionLedger
            {
                WalletId = wallet.Id,
                Type = TypeTransaction.Retention,
                Amount = command.Amount,
                TransactionDate=now,
                AuctionId = auction.Id
            });
            wallets.Add(wallet);

            var bid = new Bid
            {
                BuyerId=buyer.Id,
                AuctionId = command.AuctionId,
                Amount= command.Amount,
                BidDate = now
            };
            var extension = now >= auction.FinishDate.AddSeconds(-60);
            var datePrevious = auction.FinishDate;

            auction.CurrentLeaderId= buyer.Id;
            auction.CurrentPrice= bid.Amount;

            auction.FinishDate = extension ? auction.FinishDate.AddMinutes(2) : auction.FinishDate;
            

            try
            {
                await _bidRepository.AddBidAsync(bid, transactions, wallets, auction, ct);
                _logger.LogInformation("Puja realizada correctamente. Identificador de subasta: {AuctionId}. Identificador de usuario: {UserId}. Monto de puja: {AmountBid}",
                 auction.Id, buyer.Id, bid.Amount);
                await _auditService.LogAsync(EntityLogs.Auction, auction.Id, ActionLog.BidPlaced, buyer.Id, new {Amount =  auction.CurrentPrice}, ct );
                await _auditService.LogAsync(EntityLogs.Wallet, wallet.Id, ActionLog.BalanceHeldForBid, buyer.Id, new { Amount = bid.Amount }, ct);

             }
            catch (ConflictException) 
            {
                _logger.LogWarning("Subasta rechazada por concurrencia. Identificador de subasta: {AuctionId}",
                auction.Id);
                await _auditService.LogAsync(EntityLogs.Auction, auction.Id, ActionLog.BidRejectedForConcurrency, buyer.Id, new { Amount = command.Amount}, ct);
                throw;
            }

                if (extension)
                {
                    _logger.LogInformation("Sniping detectado. Identificador de subastas {AuctionId}. Identificador de usuario: {UserId}",
                    auction.Id, buyer.Id);
                    await _auditService.LogAsync(EntityLogs.Auction, auction.Id, ActionLog.SnipingDetected, buyer.Id,
                    new { PreviousFinishDate = datePrevious, NewFinishDate = auction.FinishDate, BidAmount = command.Amount }, ct);
                }

                await _notifier.NotifyNewBid(new CreateBidNotify
                {
                    AuctionId = auction.Id,
                    Username = FormatService.Anonimizar(buyer.Username),
                    CurrentPrice = auction.CurrentPrice,
                    BidDate = now,
                    FinishDate = auction.FinishDate,
                    Sniping = extension
                }, ct);
                if (lastBid is not null)
                {
                    var notification = new Notification
                    {
                        Type = TypeNotifications.Outbid,
                        Title = "New Bid",
                        Message = $"A new bid of {command.Amount} has been placed on the auction.",
                        AuctionId = auction.Id
                    };
                    await _notificationService.CreatedAndSendAsync(notification, lastBid.BuyerId, ct);
                    var listIdUserToNotify = await _bidRepository.GetIdByUserParticipatedInAuctions(auction.Id, ct);
                    foreach (var userId in listIdUserToNotify)
                    {
                        if (userId==buyer.Id) continue;
                        if (lastBid is not null && userId == lastBid.BuyerId) continue;
                      
                            var notificationForParticipant = new Notification
                            {
                                Type = TypeNotifications.NewBid,
                                Title = "New Bid",
                                Message = $"A new bid of {command.Amount} has been placed on the auction.",
                                AuctionId = auction.Id
                            };
                            await _notificationService.CreatedAndSendAsync(notificationForParticipant, userId, ct);
                        }
                    }

        }
    }
}
