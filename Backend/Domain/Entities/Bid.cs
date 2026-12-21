

namespace Domain.Entities
{
    public class Bid
    {
        public int Id { get; set; }
        public int AuctionId { get; set; }
        public Auction Auction { get; set; }
        public int BuyerId { get; set; }
        public User Buyer{ get; set; }
        public decimal Amount { get; set; }
        public DateTime BidDate { get; set; }
    }
}
