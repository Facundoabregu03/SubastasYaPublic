namespace Domain.Entities
{
    public class Token
    {
        public int Id { get; set; }
        public string TokenHash { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int UserId {  get; set; }
        public User User { get; set; } = null!;
        public DateTime DateIssue { get; set; } = DateTime.UtcNow;
        public DateTime DateExpiration { get; set; }
        public DateTime? DateUse { get; set; }
        public DateTime? DateRevoked { get; set; }
    }
}
