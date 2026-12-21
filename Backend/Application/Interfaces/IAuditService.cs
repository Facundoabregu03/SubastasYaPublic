
namespace Application.Interfaces
{
    public interface IAuditService
    {
        public Task LogAsync(string entity, int entityId, string action, int? userId, object details, CancellationToken ct);
    }
}
