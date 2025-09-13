using Domain.Abstractions;

namespace Domain.Entities;
public class Bid : BaseEntity
{
    public Guid AuctionId { get; set; }
    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PlacedAt { get; set; } = DateTime.UtcNow;


    public virtual Auction Auction { get; set; } = default!;
    public virtual User User { get; set; } = default!;
}