using Application.Common.Exceptions;
using Application.Features.Notifications.Commands;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Notifications.Handlers
{
    public class MarkNotificationHandler : IRequestHandler<MarkNotificationCommand>
    {
        private readonly INotificationRepository _notificactionsRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IUserRepository _userRepository;
        public MarkNotificationHandler(INotificationRepository notificactionsRepository, ICurrentUserService currentUserService, IUserRepository userRepository)
        {
            _notificactionsRepository = notificactionsRepository;
            _currentUserService = currentUserService;
            _userRepository=userRepository;
        }
        public async Task Handle(MarkNotificationCommand command, CancellationToken ct)
        {
            var uid = _currentUserService.Uid;
            if(uid == null) throw new UnauthorizedException("No estas autorizado para realizar esta accion");

            var user = await _userRepository.GetByUidAsync(uid.Value, ct);
            if(user is null) throw new NotFoundException("Surgio un error al buscar tu usuario");

            var notification = await _notificactionsRepository.GetByIdAsync(command.NotificationId, ct);
            if (notification is null) throw new NotFoundException("No se encontro la notificacion");

            if(notification.IsRead) return;

            await _notificactionsRepository.MarkNotificationAsReadAsync(notification.Id, user.Id, ct);
        }
    }
}
