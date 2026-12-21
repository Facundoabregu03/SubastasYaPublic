using Infrastructure.Repositories;
namespace SubastasYa.IntegrationTest.Repositories.BidRepositoryTest
{
    public partial class BidRepositoryTest
    {
        [Fact]
        public async Task GetHighestBidByAuction_WhenExistBid(){
            var buyerA = ConstructorUser();
            var buyerB = ConstructorUser();
            var seller = ConstructorUser();

            var category = ConstructorCategory();
            await using var context = _fixture.CreateDbContext();

            context.Users.AddRange(buyerA,buyerB,seller);
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var auction = ConstructorAuction(seller, category);
            context.Auctions.Add(auction);
            await context.SaveChangesAsync();
            
            var bidA = ConstructorBid(buyerA, auction, 100m);
            var bidB = ConstructorBid(buyerB, auction, 150m);
            var bidC = ConstructorBid(buyerA, auction, 180m);
            

            context.Bids.AddRange(bidA, bidB, bidC);
            await context.SaveChangesAsync();

            var repository = new BidRepository(context);
            var highestBid = await repository.GetHighestBidByAuctionId(auction.Id, CancellationToken.None);

            Assert.NotNull(highestBid);
            Assert.Equal(180m, highestBid.Amount);
            Assert.Equal(bidC.Id, highestBid.Id);
        }
        [Fact]
        public async Task GetBidsByAuctionId_WhenExistBids()
        {
             var buyerA = ConstructorUser();
            var buyerB = ConstructorUser();
            var seller = ConstructorUser();

            var category = ConstructorCategory();
            await using var context = _fixture.CreateDbContext();

            context.Users.AddRange(buyerA,buyerB,seller);
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var auction = ConstructorAuction(seller, category);
            var auctionB = ConstructorAuction(seller, category);

            context.Auctions.AddRange(auction, auctionB);
            await context.SaveChangesAsync();
            
            var bidA = ConstructorBid(buyerA, auction, 100m);
            var bidB = ConstructorBid(buyerB, auction, 150m);
            var bidC = ConstructorBid(buyerA, auction, 180m);
            var bidD = ConstructorBid(buyerB, auctionB, 100m);


            context.Bids.AddRange(bidA, bidB, bidC, bidD);
            await context.SaveChangesAsync();

            var repository = new BidRepository(context);
            var bids = await repository.GetBidsByAuctionId(auction.Id, CancellationToken.None);

            Assert.Equal(3, bids.Count);
            foreach(var bid in bids)
            {
                Assert.Equal(auction.Id, bid.AuctionId);
            }
        }
        [Fact]
        public async Task GetBidsByUserId_WhenExistBids()
        {
             var buyerA = ConstructorUser();
            var buyerB = ConstructorUser();
            var seller = ConstructorUser();

            var category = ConstructorCategory();
            await using var context = _fixture.CreateDbContext();

            context.Users.AddRange(buyerA,buyerB,seller);
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var auction = ConstructorAuction(seller, category);
            var auctionB = ConstructorAuction(seller, category);

            context.Auctions.AddRange(auction, auctionB);
            await context.SaveChangesAsync();
            
            var bidA = ConstructorBid(buyerA, auction, 100m);
            var bidB = ConstructorBid(buyerB, auction, 150m);
            var bidC = ConstructorBid(buyerA, auction, 180m);
            var bidD = ConstructorBid(buyerB, auctionB, 100m);


            context.Bids.AddRange(bidA, bidB, bidC, bidD);
            await context.SaveChangesAsync();

            var repository = new BidRepository(context);
            var bids = await repository.GetBidsByUserId(buyerA.Id, CancellationToken.None);

            Assert.Equal(2, bids.Count);
            foreach(var bid in bids)
            {
                Assert.Equal(buyerA.Id, bid.BuyerId);
            }
        }
        [Fact]
        public async Task GetIdByUserParticipatedInAuctions_WhenExistBids()
        {
             var buyerA = ConstructorUser();
            var buyerB = ConstructorUser();
            var buyerC = ConstructorUser();

            var seller = ConstructorUser();

            var category = ConstructorCategory();
            await using var context = _fixture.CreateDbContext();

            context.Users.AddRange(buyerA,buyerB,buyerC,seller);
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var auction = ConstructorAuction(seller, category);

            context.Auctions.Add(auction);
            await context.SaveChangesAsync();
            
            var bidA = ConstructorBid(buyerA, auction, 100m);
            var bidB = ConstructorBid(buyerB, auction, 150m);
            var bidC = ConstructorBid(buyerA, auction, 180m);
            var bidD = ConstructorBid(buyerC, auction, 200m);

            context.Bids.AddRange(bidA, bidB, bidC, bidD);
            await context.SaveChangesAsync();

            var repository = new BidRepository(context);
            var userIds = await repository.GetIdByUserParticipatedInAuctions(auction.Id, CancellationToken.None);

            Assert.Equal(3, userIds.Count);
            Assert.Contains(buyerA.Id, userIds);
            Assert.Contains(buyerB.Id, userIds);
            Assert.Contains(buyerC.Id, userIds);
        }
    }
}