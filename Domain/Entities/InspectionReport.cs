using Domain.Abstractions;

namespace Domain.Entities;

public class InspectionReport : BaseEntity
{
    public Guid ListingId { get; set; }
    public string Provider { get; set; } = string.Empty;
    public double? SohPct { get; set; }
    public int? Cycles { get; set; }
    public string? FilesJson { get; set; }
    public DateTime? VerifiedAt { get; set; }


    public virtual Listing Listing { get; set; } = default!;
}