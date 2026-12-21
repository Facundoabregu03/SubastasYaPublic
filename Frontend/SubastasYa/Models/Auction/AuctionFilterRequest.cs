namespace SubastasYa.Models.Auction
{
    public class AuctionFilterRequest {
        public string? Title { get; set; }
        public string? Status { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? Order { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
            }
}
