using Application.Common.Exceptions;
using Application.Features.Users.Commands;
using Application.Interfaces;
using Domain.Constants;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Users.Handlers
{
    public class ConfirmEmailHandler : IRequestHandler<ConfirmEmailCommand>
    {
        private readonly ITokenService _tokenService;
        private readonly ITokenRepository _tokenRepository;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<ConfirmEmailHandler> _logger;

        public ConfirmEmailHandler(ITokenService tokenService, ITokenRepository tokenRepository, IUserRepository userRepository, ILogger<ConfirmEmailHandler> logger)
        {
            _tokenService = tokenService;
            _tokenRepository = tokenRepository;
            _userRepository = userRepository;
            _logger=logger;
        }
        public async Task Handle(ConfirmEmailCommand command, CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            if (string.IsNullOrWhiteSpace(command.Token)) throw new ValidationException("Token", "Token invalido");
            var tokenHash = _tokenService.HashToken(command.Token);
            var token = await _tokenRepository.GetByHashAsync(tokenHash, ct);
            if (token == null) throw new ForbiddenException("No existe el token ingresado");
            if (!_tokenService.ValidateToken(token, TypeMail.MailConfirmation))
            {
                throw new ForbiddenException("El token tiene que ser valido");
            }
            var user = await _userRepository.GetByIdAsync(token.UserId, ct);
            if (user is null)  throw new NotFoundException("No se encontro al usuario");
            if (user.EmailConfirmed) throw new ForbiddenException("El mail ya se encuentra confirmado");
            user.EmailConfirmed=true;
            token.DateUse = now;
            await _userRepository.ConfirmEmailAsync(user, token, ct);
            _logger.LogInformation("Correo electronico cofirmado correctamente. Identificador de usuario: {UserId}. Fecha de confirmacion: {ConfirmedAt}", user.Id, now);
        }
    }
}