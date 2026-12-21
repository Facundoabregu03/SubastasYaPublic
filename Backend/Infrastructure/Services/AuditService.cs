using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using System.Text.Json;


namespace Infrastructure.Services
{
    public class AuditService: IAuditService
    {
        private readonly AppDbContext _context;
        public AuditService(AppDbContext context)
        {
            _context = context;
        }
        public async Task LogAsync(string entity, int entityId, string action, int? userId, object details, CancellationToken ct)
        {
            var log = new AuditLog
            {
                Entity = entity,
                EntityId = entityId,
                Action = action,
                UserId = userId,
                Detail = JsonSerializer.Serialize(details),
                AuditDate=DateTime.UtcNow
            };
            await _context.AuditsLogs.AddAsync(log,ct);
            await _context.SaveChangesAsync(ct);
        }

    }
}
