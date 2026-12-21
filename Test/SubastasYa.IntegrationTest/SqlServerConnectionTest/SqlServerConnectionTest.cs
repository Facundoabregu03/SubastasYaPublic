using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SubastasYa.IntegrationTest.Fixture;
namespace SubastasYa.IntegrationTest.SqlServerConnectionTest
{
    public class SqlServerConnectionTest : IClassFixture<SqlServerFixture>
    {
        private readonly SqlServerFixture _fixture;

        public SqlServerConnectionTest(SqlServerFixture fixture)
        {
            _fixture = fixture;
        }
        [Fact]
        public async Task Connect_ToSqlServer_Succes()
        {
            await using var connection = new SqlConnection(_fixture.ConnectionString);

            await connection.OpenAsync();

            Assert.Equal(System.Data.ConnectionState.Open, connection.State);
        }
        [Fact]
        public async Task Database_Migrations_CreatedExpetionsTables()
        {
            await using var context = _fixture.CreateDbContext();
            var canConnect = await context.Database.CanConnectAsync();

            Assert.True(canConnect);

            var userDataTableExists = await context.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'User'").SingleAsync();
            Assert.Equal(1, userDataTableExists);

        }
    }
}
