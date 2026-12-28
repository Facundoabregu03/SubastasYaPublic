using Domain.Entities;
using MediatR;
using Application.Interfaces;
using Application.Features.Users.Commands;
using Application.Common.Exceptions;
using Domain.Constants;
using Microsoft.Extensions.Logging;

namespace Application.Features.Users.Handlers
{
    public class CreateUserHandler : IRequestHandler<CreateUserCommand, Guid>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly IEmailService _emailService;
        private readonly ITokenService _tokenService;
        private readonly ILogger<CreateUserHandler> _logger;
        public CreateUserHandler(IUserRepository userRepository, IPasswordService passwordService, IEmailService emailService, ITokenService tokenService,ILogger<CreateUserHandler> logger)
        {
            _userRepository= userRepository;
            _passwordService = passwordService;
            _emailService= emailService;
            _tokenService= tokenService;
            _logger= logger;
        }
        public async Task<Guid> Handle(CreateUserCommand command, CancellationToken ct)
        {
           
            if (await _userRepository.ExistUserByEmailAsync(command.Email, ct)) throw new ConflictException("Se encontro Usuario con Email ya registrado");
            if (await _userRepository.ExistUserByDniAsync(command.Document, ct)) throw new ConflictException("Se encontro Usuario con Dni ya registrado");
            if (await _userRepository.ExistUserByUsernameAsync(command.Username, ct)) throw new ConflictException("Se encontro Usuario con Username ya registrado");

            _passwordService.PasswordGenerate(command.Password, out byte[] hash, out byte[] salt);
            var wallet = new Wallet { BalanceTotal=0, BalanceHeld=0 };
            var user = new User
            {
                Uid= Guid.NewGuid(),
                Document = command.Document,
                Name = command.Name,
                LastName = command.LastName,
                Username= command.Username,
                Email = command.Email,
                PasswordHash = hash,
                PasswordSalt = salt,
                Wallet = wallet
            };

            var token = _tokenService.GenerateToken();
            var tokenHash = _tokenService.HashToken(token);
            var newToken = new Token
            {
                TokenHash = tokenHash,
                Type= TypeMail.MailConfirmation,
                DateIssue= DateTime.UtcNow,
                DateExpiration= DateTime.UtcNow.AddMinutes(30)
            };

            user.Tokens.Add(newToken);
            await _userRepository.AddAsync(user, ct);
            var subject = "Confirmá tu correo electrónico";

            var htmlBody = $"""
            <h2>¡Bienvenido a SubastasYa!</h2>
            <p>Recibimos una solicitud para confirmar tu dirección de correo electrónico.</p>
            <p>Utilizá el siguiente código para confirmar tu cuenta:</p>
            <h3>{token}</h3>
            <p>Este código vence en 30 minutos.</p>
            <p>Si no solicitaste este correo, podés ignorarlo.</p>
            """;
            await _emailService.SendEmailAsync(user.Email, subject, htmlBody, ct);
            _logger.LogInformation("Usuario creado correctamente. Identificador del usuario: {UserId}",user.Id);
            return user.Uid;
        }
    }
}
