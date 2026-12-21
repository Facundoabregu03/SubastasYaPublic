using MediatR;

namespace Application.Features.Users.Commands
{
    public record ResendConfirmationEmailCommand(string Identifier):IRequest;
}
