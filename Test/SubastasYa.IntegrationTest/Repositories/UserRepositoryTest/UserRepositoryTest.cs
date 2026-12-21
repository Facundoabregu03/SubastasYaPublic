using Domain.Entities;
using SubastasYa.IntegrationTest.Fixture;

namespace SubastasYa.IntegrationTest.Repositories.UserRepositoryTest
{
    public partial class UserRepositoryTest : IClassFixture<SqlServerFixture>
    {
        private readonly SqlServerFixture _fixture;
        private string UniqueId => Guid.NewGuid().ToString("N");
        private User ConstructorUser()
        {
            var uniqueId = UniqueId;

            return new User
            {
                Uid = Guid.NewGuid(),
                Name="Test",
                LastName = "Integration",
                Username = $"user_{uniqueId}",
                Email = $"{uniqueId}@example.com",
                Document = uniqueId[..20],
                PasswordHash = new byte[] { 1, 2, 3 },
                PasswordSalt = new byte[] { 4, 5, 6 }
            };
        }
        public UserRepositoryTest(SqlServerFixture fixture)
        {
            _fixture=fixture;
        }
    }
}
