
namespace Application.DTOs.Bid
{
    public class BidTrackingDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime BidDate { get; set; }

        public int AuctionId { get; set; }
        public string AuctionTitle { get; set; } = string.Empty;
        public string AuctionStatus { get; set; } = string.Empty;

        public string AuctionImageUrl { get; set; } = string.Empty;
        public string Result { get; set; } = string.Empty;
    }
}
