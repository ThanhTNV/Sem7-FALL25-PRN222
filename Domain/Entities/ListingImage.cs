using Domain.Abstractions;

namespace Domain.Entities;
public class ListingImage : BaseEntity
{
    public Guid ListingId { get; set; }
    public string Url { get; set; } = string.Empty;
    public int Sort { get; set; }


    public virtual Listing Listing { get; set; } = default!;
}