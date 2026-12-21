using Application.Common.Exceptions;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class BidRepository: IBidRepository
    {
        private readonly AppDbContext _context;
        public BidRepository(AppDbContext context)
        {
            _context=context;
        }
        public async Task AddBidAsync(Bid bid,List<TransactionLedger> transactions, List<Wallet> wallets, Auction auction, CancellationToken ct)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(ct);
            try
            {
                _context.Wallets.UpdateRange(wallets);
                _context.Auctions.Update(auction);
                await _context.TransactionLedgers.AddRangeAsync(transactions, ct);
                await _context.Bids.AddAsync(bid, ct);
                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
            }
            catch(DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync(ct);
                _context.ChangeTracker.Clear();
                throw new ConflictException("La subasta recibio otra puja en este momento");

            }
            catch
            {
                await transaction.RollbackAsync(ct);
                _context.ChangeTracker.Clear();
                throw;
            }
            
        }
        public async Task<Bid?> GetHighestBidByAuctionId(int auctionId, CancellationToken ct)
        {
            return await _context.Bids.Where(p => p.AuctionId == auctionId).OrderByDescending(s => s.Amount).FirstOrDefaultAsync(ct);
        }
        public async Task<List<Bid>> GetBidsByAuctionId(int auctionId, CancellationToken ct)
        {
            return await _context.Bids.Include(c=> c.Buyer).AsNoTracking().Where(p => p.AuctionId == auctionId).OrderByDescending(s => s.BidDate).ToListAsync(ct);
        }
        public async Task<List<Bid>> GetBidsByUserId(int userId, CancellationToken ct)
        {
            return await _context.Bids.Include(c => c.Auction).AsNoTracking().Where(p => p.BuyerId == userId).OrderByDescending(s => s.BidDate).ToListAsync(ct);
        }
        public async Task<List<int>> GetIdByUserParticipatedInAuctions(int auctionId ,CancellationToken ct)
        {
            return await _context.Bids.AsNoTracking().Where(p => p.AuctionId == auctionId).Select(p => p.BuyerId).Distinct().ToListAsync(ct);
        }
    }
}
