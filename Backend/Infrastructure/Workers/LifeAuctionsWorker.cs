using MediatR;
using Application.Features.Auctions.Commands;
using Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Workers
{
    public class LifeAuctionsWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<LifeAuctionsWorker> _logger;
        private static readonly TimeSpan Interval = TimeSpan.FromSeconds(30);


        public LifeAuctionsWorker(IServiceScopeFactory scopeFactory, ILogger<LifeAuctionsWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken st)
        {
            using var timer = new PeriodicTimer(Interval);

            while(await timer.WaitForNextTickAsync(st))
            {
                try
                {
                    await ProcessAuctionsAsync(st);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error procesando vencidas");
                }
            }
        }
        private async Task ProcessAuctionsAsync(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var _auctionsRepository = scope.ServiceProvider.GetRequiredService<IAuctionsRepository>();
            var _mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var auctionInit = await _auctionsRepository.GetScheduledAuctionsAsync(ct);


            foreach (var auction in auctionInit)
            {
                await _mediator.Send(new ActivateAuctionCommand(auction.Id), ct);
            } 

            var auctionFinish = await _auctionsRepository.GetAuctionsActiveExpiredAsync(ct);
            

            foreach(var auction in auctionFinish)
            {
                if(auction.CurrentLeaderId is not null)
                {
                }
                await _mediator.Send(new FinishAuctionCommand(auction.Id), ct);

            }
        }
    }
}
