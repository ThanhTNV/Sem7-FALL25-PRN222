using Domain.Abstractions;

namespace Domain.Entities;

public class Contract : BaseEntity
{
    public Guid OrderId { get; set; }
    public string? TemplateId { get; set; }
    public string? JsonPayload { get; set; }
    public bool SignedBuyer { get; set; }
    public bool SignedSeller { get; set; }
    public DateTime? SignedAt { get; set; }


    public virtual Order Order { get; set; } = default!;
}