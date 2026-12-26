using Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;

namespace Infrastructure.Services
{
    public class BrevoEmailService : IEmailService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public BrevoEmailService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task SendEmailAsync(
            string email,
            string subject,
            string htmlBody,
            CancellationToken ct)
        {
            var apiKey = _configuration["Brevo:ApiKey"]
                ?? throw new InvalidOperationException("Falta configurar Brevo:ApiKey");

            var senderEmail = _configuration["Brevo:SenderEmail"]
                ?? throw new InvalidOperationException("Falta configurar Brevo:SenderEmail");

            var senderName = _configuration["Brevo:SenderName"]
                ?? throw new InvalidOperationException("Falta configurar Brevo:SenderName");

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "v3/smtp/email");

            request.Headers.Add("api-key", apiKey);

            request.Content = JsonContent.Create(new
            {
                sender = new
                {
                    name = senderName,
                    email = senderEmail
                },
                to = new[]
                {
                    new { email }
                },
                subject,
                htmlContent = htmlBody
            });

            using var response = await _httpClient.SendAsync(request, ct);

            if (!response.IsSuccessStatusCode)
            {
                var responseContent =
                    await response.Content.ReadAsStringAsync(ct);

                throw new HttpRequestException(
                    $"Brevo respondió {(int)response.StatusCode}: {responseContent}");
            }
        }
    }
}