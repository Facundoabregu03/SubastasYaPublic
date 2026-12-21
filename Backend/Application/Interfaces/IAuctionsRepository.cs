using Domain.Entities;

namespace Application.Interfaces
{
    public interface IAuctionsRepository
    {
        public Task<Auction?> GetByIdAsync(int id, CancellationToken ct);
        public Task<int> AddAsync(Auction auction, CancellationToken ct);
        public Task<int> UpdateAsync(Auction auction, CancellationToken ct);
        public Task<int> DownAuctionAsync(Auction auction, CancellationToken ct);  
        public Task<Auction?> GetByTitleAsync(string title, CancellationToken ct);
        public Task<List<Auction>> GetAllAsync(CancellationToken ct);
        public Task<List<Auction>> GetAllAuctionsActiveAsync(CancellationToken ct);
        public Task<bool> ExitsByName(string name, CancellationToken ct);
        public Task<(List<Auction> Items, int TotalCount)> GetApplyFilterAsync( string? title,
            string? status,int? categoryId,decimal? minPrice,
            decimal? maxPrice,string? order,int page,int pageSize,
            CancellationToken ct);
        public Task<List<Auction>> GetAuctionsActiveExpiredAsync(CancellationToken ct);
        public Task SetDesertAuctionAsync(Auction auction, CancellationToken ct);
        public Task FinishAuctionAsync(Auction auction, Wallet walletBuyer, Wallet walletSeller, Sale sale, List<TransactionLedger> transaction, CancellationToken ct);
        public Task<List<Auction>> GetScheduledAuctionsAsync(CancellationToken ct);
        public Task ActivateAuctionsAsync(Auction auction, CancellationToken ct);
        public Task<List<Auction>> GetAuctionsForHomeAsync(CancellationToken ct);

        public Task<List<Auction>> GetAuctionsByUserIdAsync(int uid, CancellationToken ct);

    }
}
