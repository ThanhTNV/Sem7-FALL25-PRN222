using Domain.Abstractions;
using Domain.Enum;

namespace Domain.Entities;

public class Auction : BaseEntity
{
    public Guid ListingId { get; set; }
    public decimal StartPrice { get; set; }
    public decimal Step { get; set; }
    public decimal? ReservePrice { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    public int SoftCloseSecs { get; set; } = 90;
    public AuctionStatus Status { get; set; } = AuctionStatus.Draft;


    public virtual Listing Listing { get; set; } = default!;
    public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();
}