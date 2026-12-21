namespace SubastasYa.Models.Bid
{
    public class CreateBidNotify
    {
        public decimal CurrentPrice { get; set; }
        public string Username { get; set; } = string.Empty;
        public int AuctionId { get; set; }
        public DateTime BidDate { get; set; }
        public DateTime FinishDate { get; set; }
        public bool Sniping {  get; set; }
    }
}
