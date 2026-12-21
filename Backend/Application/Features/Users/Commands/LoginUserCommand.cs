using Application.DTOs.User;
using MediatR;

namespace Application.Features.Users.Commands
{
    public record LoginUserCommand(string Identifier, string Password): IRequest<LoginResponse>;
}
