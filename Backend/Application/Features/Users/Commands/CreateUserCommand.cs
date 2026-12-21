using MediatR;

namespace Application.Features.Users.Commands
{
    public record CreateUserCommand(
        string Document,
        string Name,
        string LastName,
        string Username,
        string Email,
        string Password
        ) : IRequest<Guid>;
}
