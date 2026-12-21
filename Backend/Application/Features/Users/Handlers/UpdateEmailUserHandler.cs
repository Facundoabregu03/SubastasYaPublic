using Application.Common.Exceptions;
using Application.Features.Users.Commands;
using Application.Interfaces;
using MediatR;


namespace Application.Features.Users.Handlers
{
    public class UpdateEmailUserHandler : IRequestHandler<UpdateEmailUserCommand, bool>
    {
        private readonly IUserRepository _userRepository;
        public UpdateEmailUserHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<bool> Handle(UpdateEmailUserCommand command, CancellationToken ct)
        {
            var user = await _userRepository.GetByIdAsync(command.UserId, ct);
            if (user==null) throw new NotFoundException($"Usuario con ID {command.UserId} no fue encontrado.");

            user.Email = command.Email;
            await _userRepository.UpdateAsync(user, ct);
            return true;
        }
    }
}
