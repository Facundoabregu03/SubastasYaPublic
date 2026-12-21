namespace Domain.Entities
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string Entity { get; set; } = string.Empty;
        public int EntityId { get; set; }
        public string Action {  get; set; } = string.Empty;
        public int? UserId { get; set; }
        public string Detail { get; set; } = string.Empty;
        public DateTime AuditDate { get; set; }

    }
}
