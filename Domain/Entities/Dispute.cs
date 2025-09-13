using Domain.Abstractions;
using Domain.Enum;

namespace Domain.Entities;

public class Dispute : BaseEntity
{
    public Guid OrderId { get; set; }
    public Guid OpenedById { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? EvidenceJson { get; set; }
    public DisputeState State { get; set; } = DisputeState.Open;
    public DateTime? ResolvedAt { get; set; }


    public virtual Order Order { get; set; } = default!;
    public virtual User OpenedBy { get; set; } = default!;
}