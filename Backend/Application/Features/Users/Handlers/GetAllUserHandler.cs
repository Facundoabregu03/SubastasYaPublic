using Application.DTOs.User;
using Application.Features.Users.Queries;
using MediatR;
using Application.Interfaces;
using AutoMapper;


namespace Application.Features.Users.Handlers
{
    public class GetAllUserHandler : IRequestHandler<GetAllUsersQuery, ICollection<UserDto?>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public GetAllUserHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository= userRepository;
            _mapper=mapper;
        }
        public async Task<ICollection<UserDto?>> Handle(GetAllUsersQuery query, CancellationToken ct)
        {
            var users = await _userRepository.GetAllAsync(ct);
            return users != null ? _mapper.Map<ICollection<UserDto?>>(users) : throw new Exception("No se encontraron usuarios");
        }
    }
}
