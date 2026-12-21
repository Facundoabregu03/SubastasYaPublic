using Microsoft.AspNetCore.Components;
using SubastasYa.Models.Auction;
using SubastasYa.Services.Common;
using System.Globalization;
using System.Net.Http.Headers;

namespace SubastasYa.Services.Auction
{
    public class AuctionService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly NavigationManager _nav;
        public AuctionService(IHttpClientFactory httpClientFactory, NavigationManager nav)
        {
            _httpClientFactory=httpClientFactory;
            _nav=nav;
        }
        public async Task<List<AuctionDto>> GetAllForHomeAsync()
        {
            var client = _httpClientFactory.CreateClient("Api");
            var auctions = await client.GetFromJsonAsync<List<AuctionDto>>("api/Auction/allforhome");

            return auctions ?? new List<AuctionDto>();
        }
        public async Task<List<AuctionDto>> GetAuctionByUser()
        {
            var client = _httpClientFactory.CreateClient("Api");
            var auctions = await client.GetFromJsonAsync<List<AuctionDto>>("api/Auction/user");

            return auctions ?? new List<AuctionDto>();
        }
        public async Task<AuctionDto?> GetAuctionById(int id)
        {
            var client = _httpClientFactory.CreateClient("Api");
            var auctions = await client.GetFromJsonAsync<AuctionDto?>($"api/Auction/{id}");
            return auctions != null ? auctions : null;
        }
        public async Task AddAsync(CreateAuctionRequest request)
        {
            using var content = new MultipartFormDataContent();

            if (!string.IsNullOrWhiteSpace(request.Title)) content.Add(new StringContent(request.Title), "Title");
            if (!string.IsNullOrWhiteSpace(request.Description)) content.Add(new StringContent(request.Description), "Description");
            if (!string.IsNullOrWhiteSpace(request.BasePrice.ToString())) content.Add(new StringContent(request.BasePrice.ToString()), "BasePrice");
            if (!string.IsNullOrWhiteSpace(request.MinimumIncrement.ToString())) content.Add(new StringContent(request.MinimumIncrement.ToString()), "MinimumIncrement");
            if (!string.IsNullOrWhiteSpace(request.StartDate.ToString("O"))) content.Add(new StringContent(request.StartDate.ToString("O")), "StartDate");
            if (!string.IsNullOrWhiteSpace(request.FinishDate.ToString("O"))) content.Add(new StringContent(request.FinishDate.ToString("O")), "FinishDate");
            if (!string.IsNullOrWhiteSpace(request.CategoryId.ToString())) content.Add(new StringContent(request.CategoryId.ToString()), "CategoryId");

            if (request.Image != null)
            {
                var stream = request.Image.OpenReadStream();
                var streamContent = new StreamContent(stream);
                streamContent.Headers.ContentType = new MediaTypeHeaderValue(request.Image.ContentType);

                content.Add(streamContent, "Image", request.Image.Name);
            }
            var client = _httpClientFactory.CreateClient("Api");

            var result = await client.PostAsync($"api/Auction/add", content);

            var responseBody = await result.Content.ReadAsStringAsync();

            await result.EnsureApiSuccessAsync();
        }
        public async Task<PagedResult<AuctionCardFilterModel>> GetFiltredAuctionsAsync(AuctionFilterRequest request)
        {
            var query = new List<string>();
            if (!string.IsNullOrWhiteSpace(request.Title)) query.Add($"title={Uri.EscapeDataString(request.Title)}");
            if (!string.IsNullOrWhiteSpace(request.Status)) query.Add($"status={Uri.EscapeDataString(request.Status)}");
            if (request.CategoryId is not null) query.Add($"categoryId={request.CategoryId}");
            if (request.MinPrice is not null) query.Add($"priceMin={request.MinPrice.Value.ToString(CultureInfo.InvariantCulture)}");
            if (request.MaxPrice is not null) query.Add($"priceMax={request.MaxPrice.Value.ToString(CultureInfo.InvariantCulture)}");
            if (!string.IsNullOrWhiteSpace(request.Order)) query.Add($"order={Uri.EscapeDataString(request.Order)}");

            query.Add($"page={request.Page}");
            query.Add($"pageSize={request.PageSize}");
            var client = _httpClientFactory.CreateClient("Api");

            var result = await client.GetFromJsonAsync<PagedResult<AuctionCardFilterModel>>($"api/Auction?{string.Join("&", query)}");

            return result ?? new PagedResult<AuctionCardFilterModel>();
        }
        public async Task UpdateAsync(EditAuctionRequest request)
        {
            var client = _httpClientFactory.CreateClient("Api");
            var result = await client.PutAsJsonAsync("api/Auction/update", request);
            await result.EnsureApiSuccessAsync();

        }
    }
}
