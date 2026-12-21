using Domain.Entities;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace SubastasYa.IntegrationTest.Repositories.UserRepositoryTest
{
    public partial class UserRepositoryTest
    {
        [Fact]
        public async Task AddAsync_PersistUser_Success()
        {
            var user = ConstructorUser();
            await using var context = _fixture.CreateDbContext();
            var repository = new UserRepository(context);

            await repository.AddAsync(user, CancellationToken.None);

            await using var assertContext = _fixture.CreateDbContext();
            var result = await assertContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id==user.Id);

            Assert.NotNull(result);
            Assert.Equal(user.Email, result.Email);
        }
        public static TheoryData<string, Action<User, User>> DuplicateCases => new()
        {
            { "email", (user1, user2) => user2.Email = user1.Email },
            { "username", (user1, user2) => user2.Username = user1.Username },
            { "document", (user1, user2) => user2.Document = user1.Document },
            { "uid", (user1, user2) => user2.Uid = user1.Uid   }
        };
        [Theory]
        [MemberData(nameof(DuplicateCases))]
        public async Task AddAsync_DuplicateUser_ThrowsException(string typeIdentifier, Action<User, User> modifyUser)
        {
            var user1 = ConstructorUser();
            var user2 = ConstructorUser();
            modifyUser(user1, user2);

            await using var context = _fixture.CreateDbContext();
            var userRepository = new UserRepository(context);

            await userRepository.AddAsync(user1, CancellationToken.None);

            await using var secondContext = _fixture.CreateDbContext();
            var secondUserRepository = new UserRepository(secondContext);

            await Assert.ThrowsAsync<DbUpdateException>(async () =>
            {
                await secondUserRepository.AddAsync(user2, CancellationToken.None);
            });
        }
        [Fact]
        public async Task UpdateAsync_UpdateUser_Success()
        {
            var user = ConstructorUser();
            await using var context = _fixture.CreateDbContext();
            var userRepository = new UserRepository(context);

            await userRepository.AddAsync(user, CancellationToken.None);

            user.Name = "UserUpdate";
            user.LastName = "UpdatedLastName";

            await userRepository.UpdateAsync(user, CancellationToken.None);

            await using var assertContext = _fixture.CreateDbContext();
            var assertRepository = new UserRepository(assertContext);

            var result = await assertRepository.GetByIdAsync(user.Id, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal("UserUpdate", result.Name);
            Assert.Equal("UpdatedLastName", result.LastName);
        }

        [Fact]
        public async Task DeleteAsync_DeleteUser_Success()
        {
            var user = ConstructorUser();
            await using var context = _fixture.CreateDbContext();
            var userRepository = new UserRepository(context);

            await userRepository.AddAsync(user, CancellationToken.None);

            await userRepository.DeleteAsync(user, CancellationToken.None);

            await using var assertContext = _fixture.CreateDbContext();
            var assertRepository = new UserRepository(assertContext);

            var result = await assertRepository.GetByIdAsync(user.Id, CancellationToken.None);

            Assert.Null(result);
        }
    }
}
