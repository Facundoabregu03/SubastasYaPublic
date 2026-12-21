
namespace Domain.Entities
{
    public class Notification
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false;
        public User? User { get; set; }
        public int? UserId { get; set; }
        public Auction? Auction { get; set; }
        public int? AuctionId { get; set; }
    }
}
