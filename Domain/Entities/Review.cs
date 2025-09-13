using Domain.Abstractions;

namespace Domain.Entities;

public class Review : BaseEntity
{
    public Guid OrderId { get; set; }
    public Guid RaterId { get; set; }
    public Guid RateeId { get; set; }
    public int Score { get; set; } // 1..5
    public string? Comment { get; set; }
    public string? ImagesJson { get; set; }


    public virtual Order Order { get; set; } = default!;
    public virtual User Rater { get; set; } = default!;
    public virtual User Ratee { get; set; } = default!;
}