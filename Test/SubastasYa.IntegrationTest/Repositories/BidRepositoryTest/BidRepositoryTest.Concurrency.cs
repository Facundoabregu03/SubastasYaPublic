using Application.Common.Exceptions;
using Domain.Constants;
using Domain.Entities;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace SubastasYa.IntegrationTest.Repositories.BidRepositoryTest
{
    public partial class BidRepositoryTest
    {
        [Fact]
        public async Task AddBidAsync_ConcurrentUpdate_RollsBackSecondBid()
        {
            var seller = ConstructorUser();
            var firstBuyer = ConstructorUser();
            var secondBuyer = ConstructorUser();
            
            await using var context = _fixture.CreateDbContext();
            context.Users.AddRange(seller, firstBuyer, secondBuyer);
            await context.SaveChangesAsync();


            var firstWallet = ConstructorWallet(firstBuyer);
            var secondWallet = ConstructorWallet(secondBuyer);
            context.Wallets.AddRange(firstWallet, secondWallet);
            await context.SaveChangesAsync();

            var category = ConstructorCategory();
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var auction = ConstructorAuction(seller, category);
            context.Auctions.Add(auction);
            await context.SaveChangesAsync();

            await using var contextA = _fixture.CreateDbContext();
            await using var contextB= _fixture.CreateDbContext();

            var auctionA = await contextA.Auctions.FirstAsync(a => a.Id==auction.Id);
            var auctionB = await contextB.Auctions.FirstAsync(a => a.Id==auction.Id);

            Assert.Equal(auctionA.Version, auctionB.Version);
            var originalVersion = auctionA.Version.ToArray();

            const decimal BidAmount = 100;

            var bidA = ConstructorBid(firstBuyer, auctionA, BidAmount);
            var walletA = await contextA.Wallets.FirstAsync(w => w.Id==firstWallet.Id);
            var walletsA = new List<Wallet>() { walletA };

            var transactionA = new List<TransactionLedger>() { ConstructorTransaction(auctionA, walletA, BidAmount, TypeTransaction.Retention) };
            var repoA = new BidRepository(contextA);
            walletA.BalanceHeld += BidAmount;
            auctionA.CurrentLeaderId=firstBuyer.Id;
            auctionA.CurrentPrice=BidAmount;
            await repoA.AddBidAsync(bidA, transactionA, walletsA, auctionA, CancellationToken.None);

            Assert.NotEqual(originalVersion, auctionA.Version);

            var bidB = ConstructorBid(secondBuyer, auctionB, BidAmount);
            var walletB = await contextB.Wallets.FirstAsync(w => w.Id==secondWallet.Id);
            var walletsB = new List<Wallet>() { walletB };

            var transactionB = new List<TransactionLedger>() { ConstructorTransaction(auctionB, walletB, BidAmount, TypeTransaction.Retention) };
            var repoB = new BidRepository(contextB);
            walletB.BalanceHeld += BidAmount;
            auctionB.CurrentLeaderId=secondBuyer.Id;
            auctionB.CurrentPrice=BidAmount;

            await Assert.ThrowsAsync<ConflictException>(async () =>{ await repoB.AddBidAsync(bidB,transactionB,walletsB,auctionB,CancellationToken.None);});

            await using var assertContext= _fixture.CreateDbContext();

            var persistedAuction = await assertContext.Auctions.AsNoTracking().FirstAsync(a => a.Id==auction.Id);
            var persistedBids = await assertContext.Bids.AsNoTracking().Where(a => a.AuctionId==auction.Id).ToListAsync();
            var persitedWallet = await assertContext.Wallets.AsNoTracking().FirstAsync(w => w.Id==secondWallet.Id);
            var persistedTransaction = await assertContext.TransactionLedgers.AsNoTracking().Where(t => t.AuctionId == auction.Id && t.WalletId==secondWallet.Id).ToListAsync();

            Assert.Equal(firstBuyer.Id, persistedAuction.CurrentLeaderId);
            Assert.Equal(BidAmount, persistedAuction.CurrentPrice);

            Assert.Single(persistedBids);
            Assert.Equal(firstBuyer.Id, persistedBids[0].BuyerId);

            Assert.Equal(0, persitedWallet.BalanceHeld);
            Assert.Empty(persistedTransaction);
        }
    }
}
