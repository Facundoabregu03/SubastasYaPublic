using Application.Features.Users.Commands;
using Application.Interfaces;
using MediatR;


namespace Application.Features.Users.Handlers
{
    public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, int>
    {
        private readonly IUserRepository _userRepository;
        public DeleteUserHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<int> Handle(DeleteUserCommand command, CancellationToken ct)
        {
            var user = await _userRepository.GetByIdAsync(command.UserId, ct);
            if (user == null)
            {
                throw new Exception($"Usuario with ID {command.UserId} not found.");
            }

            await _userRepository.DeleteAsync(user, ct);
            return user.Id;
        }
    }
}
