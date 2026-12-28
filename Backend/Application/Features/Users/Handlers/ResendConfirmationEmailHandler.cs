using Application.Common.Exceptions;
using Application.Features.Users.Commands;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Users.Handlers
{
    public class ResendConfirmationEmailHandler : IRequestHandler<ResendConfirmationEmailCommand>
    {
        private readonly ITokenService _tokenService;
        private readonly ITokenRepository _tokenRepository;
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly ILogger<ResendConfirmationEmailHandler> _logger;

        public ResendConfirmationEmailHandler(ITokenService tokenService, ITokenRepository tokenRepository,
         IUserRepository userRepository, IEmailService emailService, ILogger<ResendConfirmationEmailHandler> logger)
        {
            _tokenService = tokenService;
            _tokenRepository = tokenRepository;
            _userRepository = userRepository;
            _emailService = emailService;
            _logger= logger;
        }
        public async Task Handle(ResendConfirmationEmailCommand command, CancellationToken ct)
        {
            var user = await _userRepository.GetUserByIdentifierAsync(command.Identifier, ct);
            if (user is null || user.EmailConfirmed) return;
           
            var now = DateTime.UtcNow;

            var token = _tokenService.GenerateToken();
            var tokenHash = _tokenService.HashToken(token);

            var newToken = new Token
            {
                TokenHash = tokenHash,
                Type=TypeMail.MailConfirmation,
                UserId = user.Id,
                DateIssue = now,
                DateExpiration = now.AddMinutes(30)
            };
            await _tokenRepository.RevokeActiveTokensAsync(TypeMail.MailConfirmation, user.Id, now,newToken,  ct);
            var subject = "Confirmá tu correo electrónico";

            var htmlBody = $"""
            <h2>¡Bienvenido a SubastasYa!</h2>
            <p>Recibimos una solicitud para confirmar tu dirección de correo electrónico.</p>
            <p>Utilizá el siguiente código para confirmar tu cuenta:</p>
            <h3>{token}</h3>
            <p>Este código vence en 30 minutos.</p>
            <p>Si no solicitaste este correo, podés ignorarlo.</p>
            """;
            await _emailService.SendEmailAsync(user.Email,subject, htmlBody, ct);
            _logger.LogInformation("Correo de confirmación reenviado correctamente. Identificador de usuario: {UserId}. Fecha de envio: {SentAt}", user.Id, now);
        }
    }
}
