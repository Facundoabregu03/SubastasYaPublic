namespace SubastasYa.Models.Auction
{
    public class AuctionCardFilterModel
    {
        public int Id { get; init; }
        public string Title { get; init; } = default!;
        public string ImageUrl { get; init; } = default!;
        public string CategoryName { get; init; } = default!;
        public decimal CurrentBid { get; init; }
        public DateTime FinishDate { get; init; }
        public string Status { get; init; } = default!;
    }
}
