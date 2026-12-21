using Application.Common.Exceptions;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Repositories
{
    public class AuctionsRepository:IAuctionsRepository
    {
        private readonly AppDbContext _context;
        public AuctionsRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Auction?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.Auctions.Include(s=>s.Category).Include(s=>s.Seller).FirstOrDefaultAsync(x => x.Id == id, ct);
        }
        public async Task<Auction?> GetByTitleAsync(string title, CancellationToken ct)
        {
            return await _context.Auctions.Include(s=>s.Category).Include(s=>s.Seller).FirstOrDefaultAsync(x => x.Title == title, ct);
        }
        public async Task<int> AddAsync(Auction auction, CancellationToken ct)
        {
            _context.Auctions.Add(auction);
            await _context.SaveChangesAsync(ct);
            return auction.Id;
        }
        public async Task<int> UpdateAsync(Auction auction, CancellationToken ct)
        {
            _context.Auctions.Update(auction);
            await _context.SaveChangesAsync(ct);
            return auction.Id;
        }
        public async Task<int> DownAuctionAsync(Auction auction, CancellationToken ct)
        {
            auction.Status= StatusAuction.Finished;
            auction.FinishDate=DateTime.UtcNow;
            _context.Auctions.Update(auction);

            await _context.SaveChangesAsync(ct);
            return auction.Id;
        }
        public async Task<List<Auction>> GetAllAsync(CancellationToken ct)
        {
            return await _context.Auctions.Include(s=>s.Category).AsNoTracking().ToListAsync(ct);
        }
        public async Task<List<Auction>> GetAllAuctionsActiveAsync(CancellationToken ct)
        {
            return await _context.Auctions.Include(s => s.Category).AsNoTracking().Where(s=>s.Status== StatusAuction.Active).ToListAsync(ct);
        }
        public async Task<bool> ExitsByName(string Title, CancellationToken ct)
        {
            return await _context.Auctions.AnyAsync(c => c.Title.ToLower()== Title.ToLower(), ct);
        }
        public async Task<(List<Auction> Items, int TotalCount)> GetApplyFilterAsync(string? title,
            string? status, int? categoryId, decimal? minPrice,
            decimal? maxPrice, string? order, int page, int pageSize,
            CancellationToken ct)
        {
            var query = _context.Auctions.Include(s => s.Category).AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(title)) query = query.Where(s => s.Title.Contains(title));
            if (!string.IsNullOrWhiteSpace(status)) query= query.Where(s => s.Status==status);
            if (categoryId is not null) query = query.Where(s => s.CategoryId == categoryId);
            if (minPrice is not null) query = query.Where(s => s.BasePrice >= minPrice);
            if (maxPrice is not null) query = query.Where(s => s.BasePrice <= maxPrice);

            query = order switch
            {
                OrderListing.LowerTimeLeft => query.OrderBy(s => s.FinishDate),
                OrderListing.HigherBid=> query.OrderByDescending(s=>s.CurrentPrice),
                _ => query.OrderByDescending(s => s.StartDate),
            };

            var totalCount = await query.CountAsync(ct);
            var items = await query.Skip((page-1)* pageSize).Take(pageSize).ToListAsync(ct);
            return (items, totalCount);
        }
        public async Task<List<Auction>> GetAuctionsActiveExpiredAsync(CancellationToken ct)
        {
            return await _context.Auctions.AsNoTracking().Where(s => s.Status==StatusAuction.Active && s.FinishDate <= DateTime.UtcNow).ToListAsync(ct);
        }
        public async Task SetDesertAuctionAsync(Auction auction, CancellationToken ct)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(ct);
            try
            {
                auction.Status=StatusAuction.Deserted;
                _context.Update(auction);
                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync(ct);
                throw new ConflictException("La subasta no pudo modificar el estado");

            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }

        }
        public async Task FinishAuctionAsync(Auction auction, Wallet walletBuyer, Wallet walletSeller, Sale sale, List<TransactionLedger> transaction, CancellationToken ct)
        {
            await using var transactionContext = await _context.Database.BeginTransactionAsync(ct);
            try
            {
                var saleExits = await _context.Sales.AnyAsync(v => v.AuctionId == auction.Id, ct);
                if (saleExits)
                {
                    await transactionContext.RollbackAsync(ct);
                    return;
                }
                _context.Auctions.Update(auction);
                await _context.TransactionLedgers.AddRangeAsync(transaction, ct);
                _context.Wallets.UpdateRange(walletBuyer, walletSeller);
                await _context.Sales.AddAsync(sale, ct);
                await _context.SaveChangesAsync(ct);
                await transactionContext.CommitAsync(ct);
            }
            catch (DbUpdateConcurrencyException)
            {
                await transactionContext.RollbackAsync(ct);
                throw new ConflictException("No se pudo concretar la venta de la subasta en este momento");

            }
            catch
            {
                await transactionContext.RollbackAsync(ct);
                throw;
            }

        }
        public async Task<List<Auction>> GetScheduledAuctionsAsync(CancellationToken ct)
        {
            return await _context.Auctions.AsNoTracking().Where(s => s.Status==StatusAuction.Schedule && s.StartDate <= DateTime.UtcNow).ToListAsync(ct);
        }
        public async Task ActivateAuctionsAsync(Auction auction, CancellationToken ct)
        {
            auction.Status= StatusAuction.Active;
            _context.Auctions.Update(auction);
            await _context.SaveChangesAsync(ct);
        }
        public async Task<List<Auction>> GetAuctionsForHomeAsync(CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            return await _context.Auctions
                .AsNoTracking()
                .Where(s => (s.Status==StatusAuction.Active && s.FinishDate > now) 
                || (s.Status==StatusAuction.Schedule && s.FinishDate > now))
                .ToListAsync(ct);
        }
        public async Task<List<Auction>> GetAuctionsByUserIdAsync(int userId, CancellationToken ct)
        {
            return await _context.Auctions.Include(s=>s.Category).AsNoTracking().Where(s=>s.SellerId==userId).ToListAsync(ct);
        }
    }
}
