using Domain.Constants;
using Domain.Entities;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace SubastasYa.IntegrationTest.Repositories.AuctionsRepositoryTest
{
    public partial class AuctionsRepositoryTest
    {
        [Fact]
        public async Task FinishAuctionAsync_Success()
        {
            const decimal amount = 200m;
            var now = DateTime.UtcNow;
            await using var context = _fixture.CreateDbContext();
            var seller = ConstructorUser();
            var buyer = ConstructorUser();

            var category = ConstructorCategory();
            context.Users.AddRange(seller, buyer);
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var auction = ConstructorAuction(seller, category);
            context.Auctions.Add(auction);
            await context.SaveChangesAsync();

            var walletSeller = new Wallet { UserId=seller.Id, BalanceTotal=500, BalanceHeld=0 };
            var walletBuyer = new Wallet { UserId=buyer.Id, BalanceTotal=500, BalanceHeld=amount };
            context.AddRange(walletSeller, walletBuyer);
            await context.SaveChangesAsync();

            var transactions = new List<TransactionLedger>() {
                new TransactionLedger() { AuctionId= auction.Id, Amount=amount, WalletId=walletBuyer.Id, TransactionDate=now, Type=TypeTransaction.Pay},
                new TransactionLedger() { AuctionId= auction.Id, Amount=amount, WalletId=walletSeller.Id, TransactionDate=now, Type=TypeTransaction.Charge}
            };

            var sale = new Sale { Amount=amount, AuctionId= auction.Id, SellerId=seller.Id, BuyerId=buyer.Id,SaleDate=now};

            var repository = new AuctionsRepository(context);
            auction.Status= StatusAuction.Finished;
            walletBuyer.BalanceTotal -= amount;
            walletBuyer.BalanceHeld -= amount;
            walletSeller.BalanceTotal += amount;

            await repository.FinishAuctionAsync(auction, walletBuyer, walletSeller, sale, transactions, CancellationToken.None);
            await using var assertContext = _fixture.CreateDbContext();

            var auctionPersisted = await assertContext.Auctions.AsNoTracking().FirstOrDefaultAsync(a=>a.Id==auction.Id);
            var walletBuyerPersisted = await assertContext.Wallets.AsNoTracking().FirstOrDefaultAsync(a => a.Id==walletBuyer.Id);
            var walletSellerPersisted = await assertContext.Wallets.AsNoTracking().FirstOrDefaultAsync(a => a.Id==walletSeller.Id);
            var salePersisted = await assertContext.Sales.AsNoTracking().FirstOrDefaultAsync(s => s.AuctionId==auction.Id);
            var transactionsPersisted = await assertContext.TransactionLedgers.AsNoTracking().Where(t => t.AuctionId==auction.Id).ToListAsync();


            Assert.NotNull(auctionPersisted);
            Assert.Equal(StatusAuction.Finished, auctionPersisted.Status);
            Assert.NotNull(walletBuyerPersisted);
            Assert.NotNull(walletSellerPersisted);

            Assert.Equal(300, walletBuyerPersisted.BalanceTotal);
            Assert.Equal(0, walletBuyerPersisted.BalanceHeld);

            Assert.Equal(700, walletSellerPersisted.BalanceTotal);

            Assert.NotNull(salePersisted);
            Assert.Equal(amount, salePersisted.Amount);
            Assert.Equal(buyer.Id, salePersisted.BuyerId);
            Assert.Equal(seller.Id, salePersisted.SellerId);

            Assert.Equal(2, transactionsPersisted.Count);
            Assert.Contains(transactionsPersisted, t => t.Type==TypeTransaction.Pay);
            Assert.Contains(transactionsPersisted, t => t.Type==TypeTransaction.Charge);

        }
    }
}
