using Microsoft.AspNetCore.Components;
using SubastasYa.Models.Category;

namespace SubastasYa.Services.Category
{
    public class CategoryService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public CategoryService(IHttpClientFactory httpClientFactory, NavigationManager nav)
        {
            _httpClientFactory=httpClientFactory;
        }
        public async Task<List<CategoryDto>> GetAllCategories()
        {
            var client = _httpClientFactory.CreateClient("Api");
            var puja = await client.GetFromJsonAsync<List<CategoryDto>>($"api/Category/getall");

            return puja ?? new List<CategoryDto>();
        }
    }
}