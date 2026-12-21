using Domain.Entities;
using Infrastructure.Repositories;

namespace SubastasYa.IntegrationTest.Repositories.UserRepositoryTest
{
    public partial class UserRepositoryTest
    {
        [Fact]
        public async Task GetByIdAsync_UserExists_Success()
        {
            var user = ConstructorUser();

            await using var context = _fixture.CreateDbContext();
            var repository = new UserRepository(context);

            await repository.AddAsync(user, CancellationToken.None);
            await using var assertContext = _fixture.CreateDbContext();
            var assertRepository = new UserRepository(assertContext);


            var result = await assertRepository.GetByIdAsync(user.Id, CancellationToken.None);

            Assert.NotNull(result);
        }
        [Fact]
        public async Task GetByUidAsync_UserExists_Success()
        {
            var user = ConstructorUser();

            await using var context = _fixture.CreateDbContext();
            var repository = new UserRepository(context);

            await repository.AddAsync(user, CancellationToken.None);
            await using var assertContext = _fixture.CreateDbContext();
            var assertRepository = new UserRepository(assertContext);


            var result = await assertRepository.GetByUidAsync(user.Uid, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(user.Id, result.Id);
            Assert.Equal(user.Uid, result.Uid);
        }
        [Fact]
        public async Task GetByEmailAsync_UserExists_Success()
        {
            var user = ConstructorUser();
            await using var context = _fixture.CreateDbContext();
            var userRepository = new UserRepository(context);

            await userRepository.AddAsync(user, CancellationToken.None);
            await using var assertContext = _fixture.CreateDbContext();
            var assertRepository = new UserRepository(assertContext);

            var result = await assertRepository.GetByEmailAsync(user.Email, CancellationToken.None);

            Assert.NotNull(result);
        }
        [Theory]
        [InlineData("email")]
        [InlineData("username")]

        public async Task GetUserByIdentifier_AfterPersistUser_Success(string typeIdentifier)
        {
            var user = ConstructorUser();
            await using var context = _fixture.CreateDbContext();
            var userRepository = new UserRepository(context);
            await userRepository.AddAsync(user, CancellationToken.None);

            var identifier = typeIdentifier == "email" ? user.Email : user.Username;

            await using var assertContext = _fixture.CreateDbContext();
            var assertRepository = new UserRepository(assertContext);

            var result = await assertRepository.GetUserByIdentifierAsync(identifier, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(user.Id, result.Id);
        }
        [Fact]
        public async Task GetAllAsync_ReturnsAllUsers_Success()
        {
            List<User> users = new List<User>
            {
                ConstructorUser(),
                ConstructorUser(),
                ConstructorUser()
            };
            foreach (var user in users)
            {
                await using var context = _fixture.CreateDbContext();
                var userRepository = new UserRepository(context);
                await userRepository.AddAsync(user, CancellationToken.None);
            }

            await using var assertContext = _fixture.CreateDbContext();
            var assertRepository = new UserRepository(assertContext);
            var result = await assertRepository.GetAllAsync(CancellationToken.None);

            Assert.NotNull(result);
            Assert.All(users, u => Assert.Contains(result, r => r.Id == u.Id));

        }

    }
}
