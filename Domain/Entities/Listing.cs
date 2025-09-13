using Domain.Abstractions;
using Domain.Enum;

namespace Domain.Entities;
public class Listing : BaseEntity
{
    public Guid OwnerId { get; set; }
    public ListingType Type { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public int? OdoKm { get; set; }
    public decimal? NominalKwh { get; set; }
    public double? SohPct { get; set; } // State of Health in percent
    public int? Cycles { get; set; }
    public double? DcfcPct { get; set; } // share of DC fast charge sessions
    public string? BatterySerialHash { get; set; }
    public string? LocationGeo { get; set; } // e.g., "10.77,106.69" or GeoJSON
    public decimal? PriceBuyNow { get; set; }
    public Guid? AuctionId { get; set; }
    public ListingStatus Status { get; set; } = ListingStatus.Draft;
    public bool VerifiedFlag { get; set; } = false;


    public virtual User Owner { get; set; } = default!;
    public virtual Auction? Auction { get; set; }
    public virtual InspectionReport? InspectionReport { get; set; }
    public virtual ICollection<ListingImage> Images { get; set; } = new List<ListingImage>();
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
}