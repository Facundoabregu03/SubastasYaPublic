using System.Collections;

namespace Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public Guid Uid { get; set; }
        public string Document { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public Wallet Wallet { get; set; }
        public bool EmailConfirmed { get; set; } = false;
        public ICollection<Auction> Auctions { get; set; } = new List<Auction>();
        public ICollection<AuditLog> Audits { get; set; } = new List<AuditLog>();
        public ICollection<Bid> Bids { get; set; } = new List<Bid>();
        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
        public ICollection<Sale> Buys { get; set; } = new List<Sale>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<Token> Tokens { get; set; } = new List<Token>();

    }
}
