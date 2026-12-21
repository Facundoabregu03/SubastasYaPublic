using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Repositories
{
    public class WalletRepository: IWalletRepository
    {
        private readonly AppDbContext _context;
        public WalletRepository(AppDbContext context) 
        {
            _context = context;        
        }
        public async Task<Wallet?> GetWalletByUserUid(Guid uid, CancellationToken ct)
        {
            return await _context.Wallets.Include(b => b.User).FirstOrDefaultAsync(b => b.User.Uid == uid, ct);
        }
        public async Task<Wallet?> GetWalletByUserId(int id, CancellationToken ct)
        {
            return await _context.Wallets.Include(b => b.User).FirstOrDefaultAsync(b => b.User.Id == id, ct);

        }
        public async Task DepositMoneyAsync(Wallet wallet, TransactionLedger transaction, AuditLog audit, CancellationToken ct)
        {
            await using var transactionContext = await _context.Database.BeginTransactionAsync(ct);
            try
            {
                _context.Wallets.Update(wallet);
                await _context.TransactionLedgers.AddAsync(transaction, ct);
                await _context.AuditsLogs.AddAsync(audit, ct);
                await _context.SaveChangesAsync(ct);
                await transactionContext.CommitAsync(ct);
            }
            catch
            {
                await transactionContext.RollbackAsync(ct);
                throw;
            }
        }
        public async Task<List<TransactionLedger>> GetTransactionsAsync(int id, CancellationToken ct)
        {
            var transactions = await _context.TransactionLedgers
    .               Where(t => t.WalletId == id)
    .                           ToListAsync(ct);

            return transactions;
        }



    }
}
