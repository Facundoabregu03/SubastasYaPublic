using Application.DTOs.User;
using Application.Features.Users.Queries;
using AutoMapper;
using MediatR;
using Application.Interfaces;
using Application.Common.Exceptions;

namespace Application.Features.Users.Handlers
{
    public class GetUserByUidHandler : IRequestHandler<GetUserByUidQuery, UserMeDto?>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public GetUserByUidHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }
        public async Task<UserMeDto?> Handle(GetUserByUidQuery query, CancellationToken ct)
        {
            var user = await _userRepository.GetByUidAsync(query.Uid, ct);
            return user == null ? throw new NotFoundException("Usuario no encontrado") : _mapper.Map<UserMeDto>(user);
        }
    }
}
