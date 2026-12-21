namespace Domain.Entities
{
    public class Wallet
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public decimal BalanceTotal { get; set; }
        public decimal BalanceHeld { get; set; }
        public byte[] Version { get; set; } = [];
        public List<TransactionLedger> TransactionLedgers { get; set; } = new List<TransactionLedger>();
    }
}
