using MediatR;
using Application.DTOs.User;


namespace Application.Features.Users.Queries
{
    public record GetUserByUidQuery(Guid Uid):IRequest<UserMeDto?>;
}