using Application.Interfaces;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Infrastructure.Workers;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddHostedService<LifeAuctionsWorker>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IAuctionsRepository, AuctionsRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IWalletRepository, WalletRepository>();
            services.AddScoped<IBidRepository, BidRepository>();
            services.AddScoped<IAuditService, AuditService>();
            services.AddScoped<IImageStorageService, ImageStorageService>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<ITokenRepository, TokenRepository>();
            services.AddScoped<ITokenService, TokenService>();


            return services;
        }
        public static IServiceCollection AddEmailServices(this IServiceCollection services, bool useBrevo)
        {
            if (useBrevo)
            {
            services.AddHttpClient<IEmailService, BrevoEmailService>(client => { client.BaseAddress= new Uri("https://api.brevo.com/"); });
            }
            else 
            {
                services.AddScoped<IEmailService, SmtpEmailService>();
            }
            return services;
        }
    }
}
