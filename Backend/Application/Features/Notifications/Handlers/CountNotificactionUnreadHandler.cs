using Application.Common.Exceptions;
using Application.Features.Notifications.Queries;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Notifications.Handlers
{
    public class CountNotificactionUnreadHandler : IRequestHandler<CountNotificationUnreadQuery, int>
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly INotificationRepository _notificationsRepository;
        private readonly IUserRepository _userRepository;
        public CountNotificactionUnreadHandler(ICurrentUserService currentUserService, INotificationRepository notificationsRepository, IUserRepository userRepository)
        {
            _currentUserService = currentUserService;
            _notificationsRepository = notificationsRepository;
            _userRepository = userRepository;
        }
        public async Task<int> Handle(CountNotificationUnreadQuery query, CancellationToken ct)
        {
            var uid = _currentUserService.Uid;
            if(uid is null) { throw new UnauthorizedException("Usuario no autorizada para realizar esta accion"); }

            var user = await _userRepository.GetByUidAsync(uid.Value, ct);
            if (user is null) throw new NotFoundException("No se encontro al usuario");

            int count = await _notificationsRepository.CountNotificationUnread(user.Id, ct);
            return count;
        }
    }
}
