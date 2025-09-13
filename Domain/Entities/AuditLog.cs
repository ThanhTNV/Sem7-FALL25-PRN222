using Domain.Abstractions;

namespace Domain.Entities;

public class AuditLog : BaseEntity
{
    public Guid? ActorId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public Guid? EntityId { get; set; }
    public string? MetaJson { get; set; }
    public DateTime At { get; set; } = DateTime.UtcNow;


    public virtual User? Actor { get; set; }
}