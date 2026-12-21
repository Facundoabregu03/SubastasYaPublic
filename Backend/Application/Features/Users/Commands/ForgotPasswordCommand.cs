using MediatR;

namespace Application.Features.Users.Commands
{
    public record ForgotPasswordCommand(string Email):IRequest;
}
