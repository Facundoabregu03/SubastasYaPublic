namespace Application.DTOs.Wallet
{
    public class TransactionLedgerDto
    {
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Type { get; set; } = string.Empty;

    }
}
