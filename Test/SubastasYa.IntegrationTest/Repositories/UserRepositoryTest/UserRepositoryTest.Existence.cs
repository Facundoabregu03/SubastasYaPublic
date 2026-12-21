using Domain.Entities;
using Infrastructure.Repositories;

namespace SubastasYa.IntegrationTest.Repositories.UserRepositoryTest
{
    public partial class UserRepositoryTest
    {
        [Fact]
        public async Task ExistDocument_AfterPersistUser_Success()
        {
            var user = ConstructorUser();
            await using var context = _fixture.CreateDbContext();
            var userRepository = new UserRepository(context);

            await userRepository.AddAsync(user, CancellationToken.None);
            await using var assertContext = _fixture.CreateDbContext();
            var assertRepository = new UserRepository(assertContext);

            var result = await assertRepository.ExistUserByDniAsync(user.Document, CancellationToken.None);

            Assert.True(result);
        }
        [Fact]
        public async Task ExistEmail_AfterPersistUser_Success()
        {
            var user = ConstructorUser();
            await using var context = _fixture.CreateDbContext();
            var userRepository = new UserRepository(context);

            await userRepository.AddAsync(user, CancellationToken.None);
            await using var assertContext = _fixture.CreateDbContext();
            var assertRepository = new UserRepository(assertContext);

            var result = await assertRepository.ExistUserByEmailAsync(user.Email, CancellationToken.None);

            Assert.True(result);
        }
        [Fact]
        public async Task ExistUserByUsername_AfterPersistUser_Success()
        {
            var user = ConstructorUser();
            await using var context = _fixture.CreateDbContext();
            var userRepository = new UserRepository(context);

            await userRepository.AddAsync(user, CancellationToken.None);
            await using var assertContext = _fixture.CreateDbContext();
            var assertRepository = new UserRepository(assertContext);

            var result = await assertRepository.ExistUserByUsernameAsync(user.Username, CancellationToken.None);

            Assert.True(result);
        }
        [Fact]
        public async Task WalletExist_AfterPersistUser_Success()
        {
            var user = ConstructorUser();
            user.Wallet = new Wallet
            {
                BalanceHeld=0,
                BalanceTotal=0
            };
            await using var context = _fixture.CreateDbContext();
            var userRepository = new UserRepository(context);

            await userRepository.AddAsync(user, CancellationToken.None);
            await using var assertContext = _fixture.CreateDbContext();
            var assertRepository = new WalletRepository(assertContext);

            var result = await assertRepository.GetWalletByUserId(user.Id, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(user.Id, result.UserId);
        }
        [Fact]
        public async Task ExistUserByDniAsync_UserDoesNotExist_ReturnsFalse()
        {
            await using var context = _fixture.CreateDbContext();
            var userRepository = new UserRepository(context);

            var result = await userRepository.ExistUserByDniAsync("nonexistent_dni", CancellationToken.None);
            Assert.False(result);
        }
        [Fact]
        public async Task ExistUserByUsernameAsync_UserDoesNotExist_ReturnsFalse()
        {
            await using var context = _fixture.CreateDbContext();
            var userRepository = new UserRepository(context);

            var result = await userRepository.ExistUserByUsernameAsync("nonexistent_username", CancellationToken.None);
            Assert.False(result);
        }
        [Fact]
        public async Task ExistUserByEmailAsync_UserDoesNotExist_ReturnsFalse()
        {
            await using var context = _fixture.CreateDbContext();
            var userRepository = new UserRepository(context);

            var result = await userRepository.ExistUserByEmailAsync("nonexistent_email", CancellationToken.None);
            Assert.False(result);
        }
    }
}
