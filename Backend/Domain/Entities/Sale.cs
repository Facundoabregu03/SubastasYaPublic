

namespace Domain.Entities
{
    public class Sale
    {
        public int Id { get; set; }
        public int AuctionId { get; set; }
        public Auction Auction { get; set; }
        public int SellerId { get; set; }
        public User Seller { get; set; }
        public int BuyerId { get; set; }
        public User Buyer { get; set; }
        public decimal Amount { get; set; }
        public DateTime SaleDate { get; set; }
    }
}
