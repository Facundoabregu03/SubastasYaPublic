using Application.Features.Users.Commands;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Users.Handlers
{
    public class ForgotPasswordHandler : IRequestHandler<ForgotPasswordCommand>
    {
        private readonly ITokenService _tokenService;
        private readonly ITokenRepository _tokenRepository;
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly ILogger<ForgotPasswordHandler> _logger;

        public ForgotPasswordHandler(ITokenService tokenService, ITokenRepository tokenRepository,
         IUserRepository userRepository, IEmailService emailService, ILogger<ForgotPasswordHandler> logger)
        {
            _tokenService = tokenService;
            _tokenRepository = tokenRepository;
            _userRepository = userRepository;
            _emailService = emailService;
            _logger=logger;
        }
        public async Task Handle(ForgotPasswordCommand command, CancellationToken ct) 
        {
            var user = await _userRepository.GetByEmailAsync(command.Email, ct);
            if (user is null) return;
            var token = _tokenService.GenerateToken();
            var hashToken = _tokenService.HashToken(token);
            var now = DateTime.UtcNow;

            var newToken = new Token
            {
                TokenHash = hashToken,
                Type=TypeMail.PasswordRecovery,
                UserId=user.Id,
                DateIssue= now,
                DateExpiration=now.AddMinutes(30)
            };

            await _tokenRepository.RevokeActiveTokensAsync(TypeMail.PasswordRecovery, user.Id, now, newToken, ct);

            var subject = "Recuperar contraseña";
            var htmlBody = $"""
            <h2>¡Bienvenido a SubastasYa!</h2>
            <p>Recibimos una solicitud para recuperar tu contraseña.</p>
            <p>Utilizá el siguiente código para confirmar tu identidad y podamos otorgarte la posibidad de recuperar tu contraña:</p>
            <h3>{token}</h3>
            <p>Este código vence en 30 minutos.</p>
            <p>Si no solicitaste este correo, podés ignorarlo.</p>
            """;
            await _emailService.SendEmailAsync(user.Email, subject, htmlBody, ct);
            _logger.LogInformation("Correo de recuperacion de contraseña enviado correctamente. Identificador de usuario: {UserId}. Fecha de emisión: {SentAt}.", user.Id, now);
        }
    }
}
