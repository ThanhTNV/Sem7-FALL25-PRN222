using Domain.Abstractions;
using Domain.Enum;

namespace Domain.Entities;

public class Order : BaseEntity
{
    public Guid ListingId { get; set; }
    public Guid BuyerId { get; set; }
    public Guid SellerId { get; set; }


    public OrderType OrderType { get; set; }
    public Guid? EscrowId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.PendingPayment;
    public DateTime? HandoverAt { get; set; }


    public virtual Listing Listing { get; set; } = default!;
    public virtual User Buyer { get; set; } = default!;
    public virtual User Seller { get; set; } = default!;


    public virtual Escrow? Escrow { get; set; }
    public virtual Contract? Contract { get; set; }
    public virtual Dispute? Dispute { get; set; }
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}