using Application.Common.Exceptions;
using Application.DTOs.User;
using Application.Features.Users.Commands;
using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.Features.Users.Handlers
{
    public class LoginUserHandler : IRequestHandler<LoginUserCommand, LoginResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly IJwtService _tokenService;
        private readonly ILogger<LoginUserHandler> _logger;

        public LoginUserHandler(IUserRepository userRepository, IPasswordService passwordService,
         IJwtService tokenService, ILogger<LoginUserHandler> logger)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _tokenService=tokenService;
            _logger=logger;
        }
        public async Task<LoginResponse> Handle(LoginUserCommand command, CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            var user = await _userRepository.GetUserByIdentifierAsync(command.Identifier, ct);
            if (user == null) throw new UnauthorizedException("Credenciales invalidas");
            if (!_passwordService.VerifyPassword(command.Password, user.PasswordHash, user.PasswordSalt))
                throw new UnauthorizedException("Credenciales invalidas");

            if (!user.EmailConfirmed)
            {
                _logger.LogInformation("Ingreso bloquado por no tener el correo electronico confirmado. Identificador de usuario: {UserID}", user.Id);    
                return new LoginResponse { Email= MaskEmail(user.Email), EmailConfirmed=false};    
            };
            var token =_tokenService.CreateToken(user.Uid, user.Email, user.Username); 
                _logger.LogInformation("Inicio de sesion realizado correctamente. Identificador de usuario: {UserID}. Fecha de ingreso: {LoggedAt}", user.Id, now);    
            return new LoginResponse() { Token=token, EmailConfirmed=true, Email=MaskEmail(user.Email) };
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
