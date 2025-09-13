using Domain.Abstractions;

namespace Domain.Entities;

public class Member : BaseEntity
{
    public Guid UserId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public double RatingScore { get; set; } = 0.0; // 0..5
    public string? AddressesJson { get; set; } // store as JSON string (or use owned type)


    public virtual User User { get; set; } = default!;
}