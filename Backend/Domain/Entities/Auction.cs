namespace Domain.Entities
{
    public class Auction
    {
        public int Id { get; set; }
        public int SellerId { get; set; }
        public User Seller {  get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; }= string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal BasePrice { get; set; } 
        public decimal MinimumIncrement {get; set; }
        public DateTime StartDate { get; set; }
        public DateTime FinishDate { get; set; }
        public int? CurrentLeaderId { get; set; }
        public decimal CurrentPrice { get; set; }

        public Sale? Sale { get; set; }
        public string Status { get; set; } = string.Empty;
        public byte[] Version { get; set; } = [];

        public ICollection<TransactionLedger> TransactionLedgers { get; set; } = new List<TransactionLedger>();
        public ICollection<Bid> Bids { get; set; } = new List<Bid>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    }
}
