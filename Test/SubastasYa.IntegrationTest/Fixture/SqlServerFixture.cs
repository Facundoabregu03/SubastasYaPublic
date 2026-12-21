using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Testcontainers.MsSql;

namespace SubastasYa.IntegrationTest.Fixture
{
    public class SqlServerFixture : IAsyncLifetime
    {
        private readonly MsSqlContainer _container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();
        public AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(ConnectionString).Options;

            return new AppDbContext(options);
        }
        public string ConnectionString => _container.GetConnectionString();
        public async Task InitializeAsync()
        {
            await _container.StartAsync();
            await using var context = CreateDbContext();
            await context.Database.MigrateAsync();
        }
        public async Task DisposeAsync()
        {
            await _container.DisposeAsync();
        }
    }
}
