using MediatR;


namespace Application.Features.Users.Commands
{
    public record UpdateEmailUserCommand(int UserId,string Email):IRequest<bool>;
}
