using Application.Common.Exceptions;
using Application.Features.Users.Commands;
using Application.Interfaces;
using Domain.Constants;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Users.Handlers
{
    public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand>
    {
        private readonly ITokenService _tokenService;
        private readonly ITokenRepository _tokenRepository;
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly IPasswordService _passwordService;
        private readonly ILogger<ResetPasswordHandler> _logger;

        public ResetPasswordHandler(ITokenService tokenService, ITokenRepository tokenRepository,
         IUserRepository userRepository, IEmailService emailService, IPasswordService passwordService, ILogger<ResetPasswordHandler> logger) 
        {
            _tokenService = tokenService;
            _tokenRepository = tokenRepository;
            _userRepository = userRepository;
            _emailService = emailService;
            _passwordService = passwordService;
            _logger=logger;
        }

        public async Task Handle(ResetPasswordCommand command, CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            if (string.IsNullOrWhiteSpace(command.Token)) throw new ValidationException("Token", "Token invalido");
            var tokenHash = _tokenService.HashToken(command.Token);
            var token = await _tokenRepository.GetByHashAsync(tokenHash, ct);
            if (token is null) throw new NotFoundException("No se encontro el token");
            if (!_tokenService.ValidateToken(token, TypeMail.PasswordRecovery)) throw new ForbiddenException("El token ingresado no es valido");
            var user = await _userRepository.GetByIdAsync(token.UserId, ct);
            if (user is null) throw new NotFoundException("No se encontro al usuario");

            _passwordService.PasswordGenerate(command.NewPassword, out byte[] hash, out byte[] salt);

            user.PasswordHash = hash;
            user.PasswordSalt = salt;

            token.DateUse = now;

            await _userRepository.ResetPasswordAsync(user, token, ct);

            var subject = "Tu contraseña a sido actualizada";
            var htmlBody = $"""
            <h2>¡Bienvenido a SubastasYa!</h2>
            <p>Tu contraseña a sido actualizada, ingresa a tu cuenta para confirmarlo.</p>
            <p>Si no solicitaste este correo, podés ignorarlo.</p>
            """;
            await _emailService.SendEmailAsync(user.Email, subject, htmlBody, ct);
            _logger.LogInformation("Reseteo de contraseña realizada correctamente. Identificador de usuario: {UserId}. Fecha de reseteo: {ResetAt}", user.Id, now);

        }
    }
}
