using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using SubastasYa.Models.Bid;
using SubastasYa.Services.Common;

namespace SubastasYa.Services.Bid
{
    public class BidService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly NavigationManager _nav;
        public BidService(IHttpClientFactory httpClientFactory, NavigationManager nav)
        {
            _httpClientFactory=httpClientFactory;
            _nav=nav;
        }
        public async Task<List<BidDto>> GetBidByAuctionId(int auctionId)
        {
            var client = _httpClientFactory.CreateClient("Api");
            var bid = await client.GetFromJsonAsync<List<BidDto>>($"api/Bid/subasta/{auctionId}");

            return bid ?? new List<BidDto>();
        }
        public async Task CreateBid(CreateBidRequest request)
        {
            var client = _httpClientFactory.CreateClient("Api");
            var bid = await client.PostAsJsonAsync("api/Bid/create", request);

            await bid.EnsureApiSuccessAsync();
        }
        public async Task<List<BidTrackingDto>> GetBidsByUserIdAsync()
        {
            var client = _httpClientFactory.CreateClient("Api");
            var bids = await client.GetFromJsonAsync<List<BidTrackingDto>>("api/Bid/me");
            return bids ?? new List<BidTrackingDto>();
        }
    }
}
    

