using Application.Common.Exceptions;
using Application.DTOs.User;
using Application.Features.Users.Commands;
using Application.Interfaces;
using Domain.Entities;
using MediatR;


namespace Application.Features.Users.Handlers
{
    public class LoginUserHandler : IRequestHandler<LoginUserCommand, LoginResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly IJwtService _tokenService;

        public LoginUserHandler(IUserRepository userRepository, IPasswordService passwordService, IJwtService tokenService)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _tokenService=tokenService;
        }
        public async Task<LoginResponse> Handle(LoginUserCommand command, CancellationToken ct)
        {
            var user = await _userRepository.GetUserByIdentifierAsync(command.Identifier, ct);
            if (user == null) throw new NotFoundException(command.Identifier, typeof(User));
            if (!_passwordService.VerifyPassword(command.Password, user.PasswordHash, user.PasswordSalt))
                throw new ConflictException("Contraseña incorrecta");

            if (!user.EmailConfirmed) return new LoginResponse { Email= MaskEmail(user.Email), EmailConfirmed=false};

            return new LoginResponse() { Token=_tokenService.CreateToken(user.Uid, user.Email, user.Username), EmailConfirmed=true, Email=MaskEmail(user.Email) };
        }
        private string MaskEmail(string email)
        {
            var parts = email.Split('@');

            if (parts.Length != 2)
                return "***";

            var username = parts[0];
            var domain = parts[1];

            var visible = username.Length <= 2
                ? username[..1]
                : username[..2];

            return $"{visible}***@{domain}";
        }
    }
}
