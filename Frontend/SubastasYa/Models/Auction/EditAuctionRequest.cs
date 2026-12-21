namespace SubastasYa.Models.Auction
{
    public class EditAuctionRequest
    {
        public int AuctionId { get; set; }
        public string? Title {  get; set; }
        public string? Description { get; set; }
        public decimal? BasePrice { get; set; }
        public decimal? MinimumIncrement{ get; set; }
        public DateTime? StartDate {  get; set; }
         public DateTime? FinishDate {  get; set; }
    }
}
