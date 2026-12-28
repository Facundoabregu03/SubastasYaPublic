using Application.Common.Exceptions;
using Application.Features.Notifications.Commands;
using Application.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Features.Notifications.Handlers
{
    public class MarkNotificationHandler : IRequestHandler<MarkNotificationCommand>
    {
        private readonly INotificationRepository _notificactionsRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<MarkNotificationHandler> _logger;
        public MarkNotificationHandler(INotificationRepository notificactionsRepository, ICurrentUserService currentUserService, IUserRepository userRepository, ILogger<MarkNotificationHandler> logger)
        {
            _notificactionsRepository = notificactionsRepository;
            _currentUserService = currentUserService;
            _userRepository=userRepository;
            _logger=logger;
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
            _logger.LogInformation("Se marco la notificacion como leida. Identificador de usuario: {UserId}. Identificador de nootificacion; {NotificationId}", user.Id, notification.Id);
        }
    }
}
