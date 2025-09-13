using Domain.Abstractions;
using Domain.Enum;

namespace Domain.Entities;

public class User : BaseEntity
{
    public string IdentityUserId { get; set; } = null!; // from Identity system
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public KycStatus KycStatus { get; set; } = KycStatus.None;
    public UserStatus Status { get; set; } = UserStatus.Active;


    public virtual Member? MemberProfile { get; set; }

    public virtual ICollection<Listing> Listings { get; set; } = new List<Listing>();
    public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();
    public virtual ICollection<Order> OrdersBought { get; set; } = new List<Order>();
    public virtual ICollection<Order> OrdersSold { get; set; } = new List<Order>();
    public virtual ICollection<Review> ReviewsGiven { get; set; } = new List<Review>();
    public virtual ICollection<Review> ReviewsReceived { get; set; } = new List<Review>();
    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
