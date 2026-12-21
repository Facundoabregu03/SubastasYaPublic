namespace SubastasYa.Models.Bid
{
    public class BidDto
    {
        public decimal Amount { get; set; }
        public string Username { get; set; } = string.Empty;
        public DateTime BidDate { get; set; }
    }
}
