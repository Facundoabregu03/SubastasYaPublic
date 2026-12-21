using Domain.Constants;
using Infrastructure.Repositories;

namespace SubastasYa.IntegrationTest.Repositories.AuctionsRepositoryTest
{
    public partial class AuctionsRepositoryTest
    {
        [Fact]
        public async Task GetApplyFilterAsync_Success()
        {
            await using var context = _fixture.CreateDbContext();
            var seller = ConstructorUser();
            var categoryA = ConstructorCategory();
            var categoryB = ConstructorCategory();
            context.Users.Add(seller);
            context.Categories.AddRange(categoryA, categoryB);
            await context.SaveChangesAsync();

            var auctionA = ConstructorAuction(seller, categoryA);
            auctionA.Title="Notebook Lenovo";
            auctionA.Status=StatusAuction.Active;
            auctionA.BasePrice= 120m;
            auctionA.CurrentPrice=150m;

            var auctionB = ConstructorAuction(seller, categoryA);
            auctionB.Title="Notebook Dell";
            auctionB.Status=StatusAuction.Active;
            auctionB.BasePrice= 150m;
            auctionB.CurrentPrice=250m;

            var auctionC = ConstructorAuction(seller, categoryA);
            auctionC.Title="Notebook Hp";
            auctionC.Status=StatusAuction.Active;
            auctionC.BasePrice= 180m;
            auctionC.CurrentPrice=200m;

            var auctionD = ConstructorAuction(seller, categoryB);
            auctionD.Title="Notebook Asus";
            auctionD.Status=StatusAuction.Active;
            auctionD.BasePrice= 160m;
            auctionD.CurrentPrice=300m;


            context.Auctions.AddRange(auctionA, auctionB, auctionC, auctionD);
            await context.SaveChangesAsync();

            await using var assertContext = _fixture.CreateDbContext();
            var repository = new AuctionsRepository(assertContext);

            var result = await repository.GetApplyFilterAsync(
                title:"Notebook",
                status:StatusAuction.Active,
                categoryId:categoryA.Id,
                minPrice:100m,
                maxPrice:300m,
                order:OrderListing.HigherBid,
                page:1,
                pageSize:2,
                CancellationToken.None);

            Assert.Equal(3, result.TotalCount);
            Assert.Equal(2, result.Items.Count);

            Assert.Equal(auctionB.Id, result.Items[0].Id);
            Assert.Equal(auctionC.Id, result.Items[1].Id);

        }
    }
}
