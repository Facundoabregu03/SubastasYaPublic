using Application.Common.Exceptions;
using Application.DTOs.Notification;
using Application.Features.Notifications.Queries;
using Application.Interfaces;
using AutoMapper;
using MediatR;

namespace Application.Features.Notifications.Handlers
{
    public class GetUnreadNotificationsByUserHandler : IRequestHandler<GetUnreadNotificationsByUserQuery, List<NotificationDto>>
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        public GetUnreadNotificationsByUserHandler(IUserRepository userRepository, INotificationRepository notificationsRepository, IMapper mapper, ICurrentUserService currentUserService)
        {
            _notificationRepository = notificationsRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _currentUserService=currentUserService;
        }
        public async Task<List<NotificationDto>> Handle(GetUnreadNotificationsByUserQuery query, CancellationToken ct)
        {

            var uid = _currentUserService.Uid;
            if (uid == null) { throw new UnauthorizedException("No estas autorizado para realizar esta funcion"); }

            var user = await _userRepository.GetByUidAsync(uid.Value, ct);
            if (user is null) throw new NotFoundException("Usuario no encontrado");

            var notifications = await _notificationRepository.GetNotificationsUnread(user.Id, ct);
            return _mapper.Map<List<NotificationDto>>(notifications);
            
        }
    }
}
