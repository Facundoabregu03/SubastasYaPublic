using Domain.Entities;


namespace Application.Interfaces
{
    public interface IWalletRepository
    {
        public Task<Wallet?> GetWalletByUserUid(Guid uid, CancellationToken ct);
        public Task<Wallet?> GetWalletByUserId(int id, CancellationToken ct);

        public Task DepositMoneyAsync(Wallet wallet, TransactionLedger transaction, AuditLog audit, CancellationToken ct);
        public Task<List<TransactionLedger>> GetTransactionsAsync(int id, CancellationToken ct);
    }
}
