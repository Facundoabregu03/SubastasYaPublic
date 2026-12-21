using Domain.Constants;
using Infrastructure.Repositories;

namespace SubastasYa.IntegrationTest.Repositories.AuctionsRepositoryTest
{
    public partial class AuctionsRepositoryTest
    {
        [Fact]
        public async Task GetByIdAuction_Success()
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

            await using var assertContext = _fixture.CreateDbContext();
            var repository = new AuctionsRepository(assertContext);
            var result = await repository.GetByIdAsync(auction.Id, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(auction.Id, result.Id);
            Assert.Equal(auction.Title, result.Title);
            Assert.NotNull(result.Seller);
            Assert.NotNull(result.Category);
            Assert.Equal( seller.Id,result.Seller.Id);
            Assert.Equal(category.Id,result.Category.Id);
        }
        [Fact]
        public async Task GetByTitleAuction_Success()
        {
            await using var context = _fixture.CreateDbContext();
            var seller = ConstructorUser();
            var category = ConstructorCategory();
            context.Categories.Add(category);
            context.Users.Add(seller);
            await context.SaveChangesAsync();

            const string title = "AuctionTestTitle";
            var auction = ConstructorAuction(seller, category);
            auction.Title = title;
            context.Auctions.Add(auction);
            await context.SaveChangesAsync();

            await using var assertContext = _fixture.CreateDbContext();
            var repository = new AuctionsRepository(assertContext);
            var result = await repository.GetByTitleAsync(title, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(auction.Id, result.Id);
            Assert.Equal(title, result.Title);
        }
        [Fact]
        public async Task GetAuctionsActive_Success()
        {
            await using var context = _fixture.CreateDbContext();
            var seller = ConstructorUser();
            var category = ConstructorCategory();
            context.Categories.Add(category);
            context.Users.Add(seller);
            await context.SaveChangesAsync();

            var auctionA = ConstructorAuction(seller, category);
            auctionA.Status= StatusAuction.Active;
            var auctionB = ConstructorAuction(seller, category);
            var auctionC = ConstructorAuction(seller, category);
            auctionC.Status= StatusAuction.Active;


            context.Auctions.AddRange(auctionA, auctionB, auctionC);
            await context.SaveChangesAsync();

            await using var assertContext = _fixture.CreateDbContext();
            var repository = new AuctionsRepository(assertContext);
            var result = await repository.GetAllAuctionsActiveAsync(CancellationToken.None);

            Assert.Equal(2, result.Count);
            foreach (var auction in result)
            {
                Assert.Equal(StatusAuction.Active, auction.Status);
            }
            Assert.Contains(result, a => a.Id == auctionA.Id);
            Assert.Contains(result, c => c.Id == auctionC.Id);
            Assert.All(result, a => Assert.NotNull(a.Category));
        }
        [Fact]
        public async Task GetAuctionsByUserIdAsync_Success()
        {
            await using var context = _fixture.CreateDbContext();
            var sellerA = ConstructorUser();
            var sellerB = ConstructorUser();

            var category = ConstructorCategory();
            context.Categories.Add(category);
            context.Users.AddRange(sellerA, sellerB);
            await context.SaveChangesAsync();

            var auctionA = ConstructorAuction(sellerB, category);
            var auctionB = ConstructorAuction(sellerB, category);
            var auctionC = ConstructorAuction(sellerA, category);
            var auctionD = ConstructorAuction(sellerB, category);

            context.Auctions.AddRange(auctionA, auctionB, auctionC, auctionD);
            await context.SaveChangesAsync();

            await using var assertContext = _fixture.CreateDbContext();
            var repository = new AuctionsRepository(assertContext);

            var resultA = await repository.GetAuctionsByUserIdAsync(sellerA.Id, CancellationToken.None);
            var resultB = await repository.GetAuctionsByUserIdAsync(sellerB.Id, CancellationToken.None);

            Assert.Single(resultA);
            Assert.Equal(3, resultB.Count);

            Assert.All(resultA, a => Assert.Equal(sellerA.Id, a.SellerId));
            Assert.All(resultB, b => Assert.Equal(sellerB.Id, b.SellerId));

            Assert.All(resultA, a => Assert.NotNull(a.Category));
            Assert.All(resultB, b => Assert.NotNull(b.Category));
        }
        [Fact]
        public async Task GetAllAuctionsAsync_Success()
        {
            await using var context = _fixture.CreateDbContext();
            var seller = ConstructorUser();
            var category = ConstructorCategory();
            context.Categories.Add(category);
            context.Users.Add(seller);
            await context.SaveChangesAsync();


            var auctionA = ConstructorAuction(seller, category);
            var auctionB = ConstructorAuction(seller, category);
            var auctionC = ConstructorAuction(seller, category);

            context.Auctions.AddRange(auctionA, auctionB, auctionC);
            await context.SaveChangesAsync();

            await using var assertContext = _fixture.CreateDbContext();
            var repository = new AuctionsRepository(assertContext);
            var result = await repository.GetAllAsync(CancellationToken.None);

            Assert.NotNull(result);
            Assert.Contains(result, a => a.Id == auctionA.Id);
            Assert.Contains(result, a => a.Id == auctionB.Id);
            Assert.Contains(result, a => a.Id == auctionC.Id);
            Assert.All(result, a => Assert.NotNull(a.Category));
        }
        [Fact]
        public async Task GetAuctionsActiveExpiredAsync_Success()
        {
            await using var context = _fixture.CreateDbContext();
            var seller = ConstructorUser();
            var category = ConstructorCategory();
            context.Categories.Add(category);
            context.Users.Add(seller);
            await context.SaveChangesAsync();

            var auctionA = ConstructorAuction(seller, category);
            auctionA.Status=StatusAuction.Active;
            auctionA.FinishDate = DateTime.UtcNow.AddHours(-1);
            var auctionB = ConstructorAuction(seller, category);
            var auctionC = ConstructorAuction(seller, category);
            context.Auctions.AddRange(auctionA, auctionB, auctionC);
            await context.SaveChangesAsync();

            await using var assertContext = _fixture.CreateDbContext();
            var repository = new AuctionsRepository(assertContext);
            var result= await repository.GetAuctionsActiveExpiredAsync(CancellationToken.None);

            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal(StatusAuction.Active, result[0].Status);
        }
        [Fact]
        public async Task GetScheduledAuctionsAsync_Success()
        {
            await using var context = _fixture.CreateDbContext();
            var seller = ConstructorUser();
            var category = ConstructorCategory();
            context.Categories.Add(category);
            context.Users.Add(seller);
            await context.SaveChangesAsync();

            var auctionA = ConstructorAuction(seller, category);
            auctionA.Status=StatusAuction.Schedule;
            auctionA.StartDate = DateTime.UtcNow.AddHours(-1);
            var auctionB = ConstructorAuction(seller, category);
            var auctionC = ConstructorAuction(seller, category);
            auctionC.StartDate = DateTime.UtcNow.AddHours(-1);

            auctionC.Status=StatusAuction.Schedule;
            context.Auctions.AddRange(auctionA, auctionB, auctionC);
            await context.SaveChangesAsync();

            await using var assertContext = _fixture.CreateDbContext();
            var repository = new AuctionsRepository(assertContext);
            var result = await repository.GetScheduledAuctionsAsync(CancellationToken.None);

            Assert.NotNull(result);
            Assert.All(result, r=>Assert.Equal(StatusAuction.Schedule, r.Status));
            Assert.Contains(result, r => r.Id == auctionA.Id);
            Assert.Contains(result, r => r.Id == auctionC.Id);
        }
        [Fact]
        public async Task GetAuctionsForHomeAsync_Succes()
        {
            await using var context = _fixture.CreateDbContext();
            var seller = ConstructorUser();
            var category = ConstructorCategory();
            context.Categories.Add(category);
            context.Users.Add(seller);
            await context.SaveChangesAsync();

            var auctionA = ConstructorAuction(seller, category);
            auctionA.Status=StatusAuction.Schedule;
            var auctionB = ConstructorAuction(seller, category);
            auctionB.Status=StatusAuction.Active;
            var auctionC = ConstructorAuction(seller, category);
            auctionC.Status=StatusAuction.Schedule;
            context.Auctions.AddRange(auctionA, auctionB, auctionC);
            await context.SaveChangesAsync();

            await using var assertContext = _fixture.CreateDbContext();
            var repository = new AuctionsRepository(assertContext);
            var result = await repository.GetAuctionsForHomeAsync(CancellationToken.None);
            var now = DateTime.UtcNow;

            Assert.NotNull(result);
            Assert.All(result, r => Assert.True(r.FinishDate>now));
            Assert.Contains(result, r => r.Id == auctionA.Id);
            Assert.Contains(result, r => r.Id == auctionC.Id);
            Assert.Contains(result, r => r.Id == auctionB.Id);

        }
    }
}
