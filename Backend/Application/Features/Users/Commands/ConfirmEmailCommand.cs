using MediatR;

namespace Application.Features.Users.Commands
{
    public record ConfirmEmailCommand(string Token):IRequest;
}
