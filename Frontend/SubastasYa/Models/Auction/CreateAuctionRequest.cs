using Microsoft.AspNetCore.Components.Forms;

namespace SubastasYa.Models.Auction
{
    public class CreateAuctionRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal BasePrice { get; set; }
        public decimal MinimumIncrement { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime FinishDate { get; set; }
        public int CategoryId { get; set; }
        public IBrowserFile Image { get; set; }
    }
}

