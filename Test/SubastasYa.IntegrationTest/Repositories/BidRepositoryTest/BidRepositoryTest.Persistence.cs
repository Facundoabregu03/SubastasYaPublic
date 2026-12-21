using Application.Features.Bids.Handlers;
using Domain.Constants;
using Domain.Entities;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace SubastasYa.IntegrationTest.Repositories.BidRepositoryTest
{
    public partial class BidRepositoryTest
    {
        [Fact]
        public async Task AddBidAsync_PersistBidAndRelatedChanges_Success()
        {
            var seller = ConstructorUser();
            var buyer = ConstructorUser();
            var category = ConstructorCategory();

            await using var context= _fixture.CreateDbContext();

            await context.Users.AddRangeAsync(seller, buyer);
            await context.Categories.AddAsync(category);
            await context.SaveChangesAsync();

            var walletBuyer = ConstructorWallet(buyer);
            var walletSeller = ConstructorWallet(seller);
            context.Wallets.AddRange(walletBuyer, walletSeller);
            await context.SaveChangesAsync();


            var auction = ConstructorAuction(seller, category);
            context.Auctions.Add(auction);
            await context.SaveChangesAsync();

            const decimal bidAmount = 150m;
            walletBuyer.BalanceHeld += bidAmount;

            auction.CurrentLeaderId = buyer.Id;
            auction.CurrentPrice = bidAmount;

            var bid = ConstructorBid(buyer, auction, bidAmount);

            var transactions = new List<TransactionLedger>
            {
                ConstructorTransaction(auction, walletBuyer, bidAmount, TypeTransaction.Retention)
            };

            var wallets= new List<Wallet> { walletBuyer };

            var respository = new BidRepository(context);

            await respository.AddBidAsync(bid, transactions, wallets, auction, CancellationToken.None);

            await using var assertContext = _fixture.CreateDbContext();

            var persistedBid = await assertContext.Bids.AsNoTracking().FirstOrDefaultAsync(b=> b.Id==bid.Id);
            var persistedWallet = await assertContext.Wallets.AsNoTracking().FirstOrDefaultAsync(w => w.Id==walletBuyer.Id);
            var persistedAuction = await assertContext.Auctions.AsNoTracking().FirstOrDefaultAsync(a => a.Id==auction.Id);
            var persitedTransaction = await assertContext.TransactionLedgers.AsNoTracking().FirstOrDefaultAsync(t => t.WalletId==walletBuyer.Id && t.AuctionId==auction.Id);

            Assert.NotNull(persistedBid);
            Assert.Equal(bidAmount, persistedBid.Amount);
            Assert.Equal(buyer.Id, persistedBid.BuyerId);
            Assert.Equal(auction.Id, persistedBid.AuctionId);

            Assert.NotNull(persistedWallet);
            Assert.Equal(1000, persistedWallet.BalanceTotal);
            Assert.Equal(bidAmount, persistedWallet.BalanceHeld);

            Assert.NotNull(persistedAuction);
            Assert.Equal(buyer.Id, persistedAuction.CurrentLeaderId);
            Assert.Equal(bidAmount, persistedAuction.CurrentPrice);

            Assert.NotNull(persitedTransaction);
            Assert.Equal(TypeTransaction.Retention, persitedTransaction.Type);
            Assert.Equal(bidAmount, persitedTransaction.Amount);
        }
        [Fact]
        public async Task AddBidAsync_PersistNewBidAndReplace_Success()
        {
            var seller = ConstructorUser();
            var newBuyer = ConstructorUser();
            var buyer = ConstructorUser();
            var category = ConstructorCategory();

            await using var context = _fixture.CreateDbContext();

            await context.Users.AddRangeAsync(seller, buyer, newBuyer);
            await context.Categories.AddAsync(category);
            await context.SaveChangesAsync();

            var walletBuyer = ConstructorWallet(buyer);
            var walletSeller = ConstructorWallet(seller);
            var walletNewBuyer = ConstructorWallet(newBuyer);
            context.Wallets.AddRange(walletBuyer, walletSeller, walletNewBuyer);
            await context.SaveChangesAsync();


            var auction = ConstructorAuction(seller, category);
            const decimal bidAmount = 150m;
            walletBuyer.BalanceHeld += bidAmount;

            auction.CurrentLeaderId = buyer.Id;
            auction.CurrentPrice = bidAmount;
            context.Auctions.Add(auction);
            await context.SaveChangesAsync();

            const decimal secondBidAmount = 200m;
            var bid = ConstructorBid(newBuyer, auction, secondBidAmount);
            walletBuyer.BalanceHeld-=bidAmount;
            walletNewBuyer.BalanceHeld += secondBidAmount;
            auction.CurrentLeaderId= newBuyer.Id;
            auction.CurrentPrice= secondBidAmount;

            List<TransactionLedger> transactions = new List<TransactionLedger>() { ConstructorTransaction(auction, walletBuyer, bidAmount, TypeTransaction.Release), ConstructorTransaction(auction, walletNewBuyer, secondBidAmount, TypeTransaction.Retention) };
            List<Wallet> wallets = new List<Wallet>() { walletBuyer, walletNewBuyer };

            var repository = new BidRepository(context);
            await repository.AddBidAsync(bid, transactions, wallets, auction, CancellationToken.None);

            await using var assertContext = _fixture.CreateDbContext();

            var persistedBid = await assertContext.Bids.AsNoTracking().FirstOrDefaultAsync(b => b.Id==bid.Id);
            var persistedWallet = await assertContext.Wallets.AsNoTracking().Where(w => w.Id==walletBuyer.Id || w.Id==walletNewBuyer.Id).ToListAsync();
            var persistedAuction = await assertContext.Auctions.AsNoTracking().FirstOrDefaultAsync(a => a.Id==auction.Id);
            var persitedTransactions = await assertContext.TransactionLedgers.AsNoTracking().Where(t => (t.WalletId==walletBuyer.Id|| t.WalletId==walletNewBuyer.Id) && t.AuctionId==auction.Id).ToListAsync();

            Assert.NotNull(persistedAuction);
            Assert.Equal(newBuyer.Id, persistedAuction.CurrentLeaderId);
            Assert.Equal(secondBidAmount, persistedAuction.CurrentPrice);

            Assert.Equal(2, persitedTransactions.Count);
            var release = persitedTransactions.FirstOrDefault(t => t.Type==TypeTransaction.Release);
            var retention = persitedTransactions.FirstOrDefault(t => t.Type==TypeTransaction.Retention);

            Assert.NotNull(retention);
            Assert.NotNull(release);

            Assert.Equal(secondBidAmount, retention.Amount);
            Assert.Equal(bidAmount, release.Amount);
            Assert.Equal(TypeTransaction.Retention, retention.Type);
            Assert.Equal(TypeTransaction.Release, release.Type);

            Assert.Equal(walletNewBuyer.Id, retention.WalletId);
            Assert.Equal(walletBuyer.Id, release.WalletId);

            Assert.NotNull(persistedBid);
            Assert.Equal(newBuyer.Id, persistedBid.BuyerId);
            Assert.Equal(secondBidAmount, persistedBid.Amount);

            Assert.Equal(2, persistedWallet.Count);
            var walletFirst = persistedWallet.FirstOrDefault(w => w.UserId == buyer.Id);
            var walletSecond = persistedWallet.FirstOrDefault(w => w.UserId == newBuyer.Id);
            Assert.NotNull(walletFirst);
            Assert.NotNull(walletSecond);
            Assert.Equal(0, walletFirst.BalanceHeld);
            Assert.Equal(secondBidAmount, walletSecond.BalanceHeld);

        }


    }
}
