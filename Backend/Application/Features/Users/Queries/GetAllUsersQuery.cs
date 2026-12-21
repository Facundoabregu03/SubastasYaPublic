using MediatR;
using Application.DTOs.User;


namespace Application.Features.Users.Queries
{
    public record GetAllUsersQuery():IRequest<ICollection<UserDto?>>;
}
