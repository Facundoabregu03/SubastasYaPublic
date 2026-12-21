namespace SubastasYa.Models.Wallet
{
    public class WalletDto
    {
        public decimal BalanceTotal { get; set; }
        public decimal BalanceHeld { get; set; }
        public decimal BalanceAvailable => BalanceTotal-BalanceHeld;
    }
}
