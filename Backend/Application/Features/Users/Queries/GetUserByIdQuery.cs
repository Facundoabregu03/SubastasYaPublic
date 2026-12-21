using MediatR;
using Application.DTOs.User;


namespace Application.Features.Users.Queries
{
    public record GetUserByIdQuery(int UserId):IRequest<UserDto?>;
}
