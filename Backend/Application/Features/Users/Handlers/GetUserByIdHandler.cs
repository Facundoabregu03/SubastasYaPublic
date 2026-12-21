using Application.DTOs.User;
using Application.Features.Users.Queries;
using AutoMapper;
using MediatR;
using Application.Interfaces;
using Application.Common.Exceptions;

namespace Application.Features.Users.Handlers
{
    public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public GetUserByIdHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }
        public async Task<UserDto?> Handle(GetUserByIdQuery query, CancellationToken ct)
        {
            var user = await _userRepository.GetByIdAsync(query.UserId, ct);
            return user == null ? throw new NotFoundException("Usuario no encontrado") : _mapper.Map<UserDto?>(user);
        }
    }
}
