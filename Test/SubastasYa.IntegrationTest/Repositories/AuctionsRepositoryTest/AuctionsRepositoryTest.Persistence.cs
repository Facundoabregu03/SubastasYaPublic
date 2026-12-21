using Domain.Constants;
using Domain.Entities;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace SubastasYa.IntegrationTest.Repositories.AuctionsRepositoryTest
{
    public partial class AuctionsRepositoryTest
    {
        [Fact]
        public async Task AddAuction_Success()
        {
            await using var context = _fixture.CreateDbContext();
            var seller = ConstructorUser();
            var category = ConstructorCategory();
            context.Categories.Add(category);
            context.Users.Add(seller);

            await context.SaveChangesAsync();

            var auction = ConstructorAuction(seller, category);

            var repository = new AuctionsRepository(context);
            var result = await repository.AddAsync(auction, CancellationToken.None);

            await using var assertionContext = _fixture.CreateDbContext();
            var persistedAuction= await assertionContext.Auctions.AsNoTracking().FirstOrDefaultAsync(a => a.Id == result);
            Assert.True(result>0);
            Assert.NotNull(persistedAuction);
            Assert.Equal(auction.Title, persistedAuction.Title);
            Assert.Equal(auction.SellerId, persistedAuction.SellerId);
            Assert.Equal(auction.CategoryId, persistedAuction.CategoryId);
        }
        [Fact]
        public async Task UpdateAuction_Success()
        {
            await using var context = _fixture.CreateDbContext();
            var seller = ConstructorUser();
            var category = ConstructorCategory();
            context.Categories.Add(category);
            context.Users.Add(seller);

            await context.SaveChangesAsync();

            var auction = ConstructorAuction(seller, category);
            context.Auctions.Add(auction);
            await context.SaveChangesAsync();

            var repository = new AuctionsRepository(context);
            var newTitle = "Updated Auction Title";
            auction.Title = newTitle;
            var result = await repository.UpdateAsync(auction, CancellationToken.None);

            await using var assertionContext = _fixture.CreateDbContext();
            var persistedAuction = await assertionContext.Auctions.AsNoTracking().FirstOrDefaultAsync(a => a.Id == result);
            Assert.Equal(auction.Id, result);
            Assert.NotNull(persistedAuction);
            Assert.Equal(newTitle, persistedAuction.Title);
        }
        [Fact]
        public async Task DownAuction_Success()
        {
            await using var context = _fixture.CreateDbContext();
            var seller = ConstructorUser();
            var category = ConstructorCategory();
            context.Categories.Add(category);
            context.Users.Add(seller);

            await context.SaveChangesAsync();

            var auction = ConstructorAuction(seller, category);
            var originalFinishDate = auction.FinishDate;
            context.Auctions.Add(auction);
            await context.SaveChangesAsync();

            var repository = new AuctionsRepository(context);
            var result = await repository.DownAuctionAsync(auction, CancellationToken.None);

            await using var assertionContext = _fixture.CreateDbContext();
            var persistedAuction = await assertionContext.Auctions.AsNoTracking().FirstOrDefaultAsync(a => a.Id == result);
            Assert.Equal(auction.Id, result);
            Assert.NotNull(persistedAuction);
            Assert.Equal(StatusAuction.Finished, persistedAuction.Status);
            Assert.NotEqual(originalFinishDate, persistedAuction.FinishDate);
        }
        [Fact]
        public async Task ActivateAuction_Success()
        {
            await using var context = _fixture.CreateDbContext();
            var seller = ConstructorUser();
            var category = ConstructorCategory();
            context.Categories.Add(category);
            context.Users.Add(seller);

            await context.SaveChangesAsync();

            var auction = ConstructorAuction(seller, category);
            context.Auctions.Add(auction);
            await context.SaveChangesAsync();

            var repository = new AuctionsRepository(context);
            await repository.ActivateAuctionsAsync(auction, CancellationToken.None);

            await using var assertionContext = _fixture.CreateDbContext();
            var persistedAuction = await assertionContext.Auctions.AsNoTracking().FirstOrDefaultAsync(a => a.Id == auction.Id);
            Assert.NotNull(persistedAuction);
            Assert.Equal(StatusAuction.Active, persistedAuction.Status);
        }
        [Fact]
        public async Task SetDesertAuction_Success()
        {
            await using var context = _fixture.CreateDbContext();
            var seller = ConstructorUser();
            var category = ConstructorCategory();
            context.Categories.Add(category);
            context.Users.Add(seller);
            await context.SaveChangesAsync();

            var auction = ConstructorAuction(seller, category);
            context.Auctions.Add(auction);
            await context.SaveChangesAsync();

            var repository = new AuctionsRepository(context);
            await repository.SetDesertAuctionAsync(auction, CancellationToken.None);
            await using var assertionContext = _fixture.CreateDbContext();
            var persistedAuction = await assertionContext.Auctions.AsNoTracking().FirstOrDefaultAsync(a => a.Id == auction.Id);
            Assert.NotNull(persistedAuction);
            Assert.Equal(StatusAuction.Deserted, persistedAuction.Status);
        }
        
    } 
}
