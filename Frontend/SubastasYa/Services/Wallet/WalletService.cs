using SubastasYa.Models.Wallet;

namespace SubastasYa.Services.Wallet
{
    public class WalletService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public WalletService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<WalletDto?> GetMeWalletAsync()
        {
            var client = _httpClientFactory.CreateClient("Api");
            var user = await client.GetFromJsonAsync<WalletDto?>($"api/Wallet/me");
            return user ?? null;
        }
        public async Task DepositAsync(decimal amount)
        {
            Console.WriteLine($"BilleteraService: Iniciando deposito de {amount}.");
            var client = _httpClientFactory.CreateClient("Api");
            var response = await client.PostAsJsonAsync($"api/Wallet/deposit", new { Amount = amount });
            var content= await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Error al depositar ({(int)response.StatusCode}): {content}");
            }
        }
        public async Task<List<TransactionLedgerDto>> GetTransactionsAsync()
        {
            var client = _httpClientFactory.CreateClient("Api");
            var response = await client.GetFromJsonAsync<List<TransactionLedgerDto>>($"api/Wallet/transactions");
            return response ?? new List<TransactionLedgerDto>();
        }
    }
}
