using MediatR;

namespace Application.Features.Users.Commands
{
    public record ResetPasswordCommand(string NewPassword, string Token):IRequest;
}
