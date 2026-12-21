using Application.Common.Exceptions;
using Application.DTOs.Notification;
using Application.Features.Notifications.Queries;
using Application.Interfaces;
using AutoMapper;
using MediatR;
using System.Globalization;

namespace Application.Features.Notifications.Handlers
{
    public class GetNotificationByUserHandler : IRequestHandler<GetNotificationByUserQuery, List<NotificationDto>>
    {
        private readonly INotificationRepository _notificationsRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMapper _mapper;
        private readonly IUserRepository _userRepository;
        public GetNotificationByUserHandler(INotificationRepository notificationsRepository, IMapper mapper,  IUserRepository userRepository, ICurrentUserService currentService)
        {
            _currentUserService = currentService;
            _notificationsRepository = notificationsRepository;
            _mapper = mapper;
            _userRepository = userRepository;
        }
        public async Task<List<NotificationDto>> Handle(GetNotificationByUserQuery query, CancellationToken ct)
        {
            var uid = _currentUserService.Uid;
            if (uid == null) { throw new UnauthorizedException("No estas autorizado para realizar esta funcion"); }

            var user = await _userRepository.GetByUidAsync(uid.Value, ct);
            if (user is null) throw new NotFoundException("No se encontro al usuario");

            var notifications = await _notificationsRepository.GetNotificationsByUserIdAsync(user.Id, ct);

            return _mapper.Map<List<NotificationDto>>(notifications);
        }
    }
}
