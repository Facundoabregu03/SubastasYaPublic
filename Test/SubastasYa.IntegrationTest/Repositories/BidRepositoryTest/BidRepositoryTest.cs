using Domain.Constants;
using Domain.Entities;
using SubastasYa.IntegrationTest.Fixture;

namespace SubastasYa.IntegrationTest.Repositories.BidRepositoryTest
{
    public partial class BidRepositoryTest : IClassFixture<SqlServerFixture>
    {
        private readonly SqlServerFixture _fixture;
        public BidRepositoryTest(SqlServerFixture fixture)
        {
            _fixture = fixture;
        }
        private string UniqueId => Guid.NewGuid().ToString("N");
        private User ConstructorUser()
        {
            var uniqueId = UniqueId;

            return new User
            {
                Uid = Guid.NewGuid(),
                Name="Test",
                LastName = "Integration",
                Username = $"user_{uniqueId}",
                Email = $"{uniqueId}@example.com",
                Document = uniqueId[..20],
                PasswordHash = new byte[] { 1, 2, 3 },
                PasswordSalt = new byte[] { 4, 5, 6 }
            };
        }
        private Wallet ConstructorWallet(User user)
        {
            return new Wallet
            {
                User = user,
                BalanceHeld = 0,
                BalanceTotal = 1000
            };
        }
        private Category ConstructorCategory()
        {
            return new Category
            {
                Name = $"Test Category {UniqueId[..5]}",
                IconUrl = "test-icon.png"
            };
        }
        private Auction ConstructorAuction(User seller, Category category)
        {
            return new Auction
            {
                Title = "Test Auction",
                Description = "Test Description",
                StartDate = DateTime.UtcNow,
                FinishDate = DateTime.UtcNow.AddDays(1),
                BasePrice = 100,
                MinimumIncrement = 10,
                CurrentPrice=100,
                SellerId = seller.Id,
                CategoryId = category.Id,
                ImageUrl= "test-image.png",
                Status=StatusAuction.Active
            };
        }
        private Bid ConstructorBid(User buyer, Auction auction, decimal amount)
        {
            return new Bid
            {
                BuyerId = buyer.Id,
                AuctionId = auction.Id,
                Amount = amount,
                BidDate = DateTime.UtcNow
            };
        }
        private TransactionLedger ConstructorTransaction(Auction auction, Wallet wallet, decimal amount, string type)
        {
            return new TransactionLedger { AuctionId= auction.Id, Amount=amount, WalletId=wallet.Id, TransactionDate=DateTime.UtcNow, Type=type };
        }
    }
}
