using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.EntityConfigurations;

public class UserEntityConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.ToTable("domain_users");
        b.HasKey(x => x.Id);


        b.Property(x => x.Email).IsRequired().HasMaxLength(255);
        b.Property(x => x.Phone).HasMaxLength(32);

        b.Property(x => x.KycStatus).HasConversion<int>();
        b.Property(x => x.Status).HasConversion<int>();


        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasIndex(x => x.Email).IsUnique();
        b.HasIndex(x => new { x.Status });

        b.HasOne(x => x.MemberProfile)
            .WithOne(x => x.User)
            .HasForeignKey<Domain.Entities.Member>(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne<IdentityUser>()
            .WithOne()
            .HasForeignKey<User>(x => x.IdentityUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class MemberEntityConfiguration : IEntityTypeConfiguration<Domain.Entities.Member>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Member> b)
    {
        b.ToTable("members");
        b.HasKey(x => x.UserId);


        b.Property(x => x.DisplayName).IsRequired().HasMaxLength(128);
        b.Property(x => x.RatingScore);
        b.Property(x => x.AddressesJson);
    }
}

public class ListingEntityConfiguration : IEntityTypeConfiguration<Listing>
{
    public void Configure(EntityTypeBuilder<Listing> b)
    {
        b.ToTable("listings");
        b.HasKey(x => x.Id);


        b.Property(x => x.Type).HasConversion<int>();
        b.Property(x => x.Make).IsRequired().HasMaxLength(100);
        b.Property(x => x.Model).IsRequired().HasMaxLength(120);
        b.Property(x => x.Year).IsRequired();
        b.Property(x => x.OdoKm);
        b.Property(x => x.NominalKwh).HasPrecision(18, 2);
        b.Property(x => x.SohPct);
        b.Property(x => x.Cycles);
        b.Property(x => x.DcfcPct);
        b.Property(x => x.BatterySerialHash).HasMaxLength(128);
        b.Property(x => x.LocationGeo).HasMaxLength(128);
        b.Property(x => x.PriceBuyNow).HasPrecision(18, 2);
        b.Property(x => x.Status).HasConversion<int>();
        b.Property(x => x.VerifiedFlag);
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasIndex(x => new { x.Type, x.Make, x.Model, x.Year });
        b.HasIndex(x => x.SohPct);
        b.HasIndex(x => x.OdoKm);
        b.HasIndex(x => x.PriceBuyNow);
        b.HasIndex(x => x.Status);
        b.HasIndex(x => x.VerifiedFlag);

        b.HasOne(x => x.Owner)
            .WithMany(u => u.Listings)
            .HasForeignKey(x => x.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);


        b.HasOne(x => x.Auction)
            .WithOne(a => a.Listing)
            .HasForeignKey<Listing>(x => x.AuctionId)
            .OnDelete(DeleteBehavior.SetNull);


        b.HasMany(x => x.Images)
            .WithOne(i => i.Listing)
            .HasForeignKey(i => i.ListingId)
            .OnDelete(DeleteBehavior.Cascade);


        b.HasOne(x => x.InspectionReport)
            .WithOne(r => r.Listing)
            .HasForeignKey<InspectionReport>(r => r.ListingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class ListingImageEntityConfiguration : IEntityTypeConfiguration<ListingImage>
{
    public void Configure(EntityTypeBuilder<ListingImage> b)
    {
        b.ToTable("listing_images");
        b.HasKey(x => x.Id);


        b.Property(x => x.Url).IsRequired().HasMaxLength(1024);
        b.Property(x => x.Sort);
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasIndex(x => new { x.ListingId, x.Sort });
    }
}

public class AuctionEntityConfiguration : IEntityTypeConfiguration<Auction>
{
    public void Configure(EntityTypeBuilder<Auction> b)
    {
        b.ToTable("auctions");
        b.HasKey(x => x.Id);


        b.Property(x => x.StartPrice).HasPrecision(18, 2);
        b.Property(x => x.Step).HasPrecision(18, 2);
        b.Property(x => x.ReservePrice).HasPrecision(18, 2);
        b.Property(x => x.StartAt).IsRequired();
        b.Property(x => x.EndAt).IsRequired();
        b.Property(x => x.SoftCloseSecs).HasDefaultValue(90);
        b.Property(x => x.Status).HasConversion<int>();
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasIndex(x => x.Status);
        b.HasIndex(x => new { x.StartAt, x.EndAt });

        b.HasOne(x => x.Listing)
            .WithOne(l => l.Auction)
            .HasForeignKey<Auction>(x => x.ListingId)
            .OnDelete(DeleteBehavior.Cascade);


        b.HasMany(x => x.Bids)
            .WithOne(bd => bd.Auction)
            .HasForeignKey(bd => bd.AuctionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class BidEntityConfiguration : IEntityTypeConfiguration<Bid>
{
    public void Configure(EntityTypeBuilder<Bid> b)
    {
        b.ToTable("bids");
        b.HasKey(x => x.Id);
        b.Property(x => x.Amount).HasPrecision(18, 2);
        b.Property(x => x.PlacedAt).IsRequired();
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasIndex(x => new { x.AuctionId, x.PlacedAt });
        b.HasIndex(x => new { x.AuctionId, x.Amount });

        b.HasOne(x => x.User)
            .WithMany(u => u.Bids)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.ToTable("orders");
        b.HasKey(x => x.Id);


        b.Property(x => x.OrderType).HasConversion<int>();
        b.Property(x => x.Status).HasConversion<int>();
        b.Property(x => x.HandoverAt);
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasIndex(x => x.Status);
        b.HasIndex(x => new { x.ListingId, x.BuyerId, x.SellerId });

        b.HasOne(x => x.Listing)
            .WithMany(l => l.Orders)
            .HasForeignKey(x => x.ListingId)
            .OnDelete(DeleteBehavior.Restrict);


        b.HasOne(x => x.Buyer)
            .WithMany(u => u.OrdersBought)
            .HasForeignKey(x => x.BuyerId)
            .OnDelete(DeleteBehavior.Restrict);


        b.HasOne(x => x.Seller)
            .WithMany(u => u.OrdersSold)
            .HasForeignKey(x => x.SellerId)
            .OnDelete(DeleteBehavior.Restrict);


        b.HasOne(x => x.Escrow)
            .WithOne(e => e.Order)
            .HasForeignKey<Order>(x => x.EscrowId)
            .OnDelete(DeleteBehavior.SetNull);


        b.HasOne(x => x.Contract)
            .WithOne(c => c.Order)
            .HasForeignKey<Domain.Entities.Contract>(c => c.OrderId)
            .OnDelete(DeleteBehavior.Cascade);


        b.HasOne(x => x.Dispute)
            .WithOne(d => d.Order)
            .HasForeignKey<Dispute>(d => d.OrderId)
            .OnDelete(DeleteBehavior.Cascade);


        b.HasMany(x => x.Payments)
            .WithOne(p => p.Order)
            .HasForeignKey(p => p.OrderId)
            .OnDelete(DeleteBehavior.Cascade);


        b.HasMany(x => x.Reviews)
            .WithOne(r => r.Order)
            .HasForeignKey(r => r.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class EscrowEntityConfiguration : IEntityTypeConfiguration<Escrow>
{
    public void Configure(EntityTypeBuilder<Escrow> b)
    {
        b.ToTable("escrows");
        b.HasKey(x => x.Id);


        b.Property(x => x.Provider).IsRequired().HasMaxLength(80);
        b.Property(x => x.HoldAmount).HasPrecision(18, 2);
        b.Property(x => x.Fee).HasPrecision(18, 2);
        b.Property(x => x.State).HasConversion<int>();
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasIndex(x => new { x.Provider, x.State });
    }
}

public class ContractEntityConfiguration : IEntityTypeConfiguration<Domain.Entities.Contract>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Contract> b)
    {
        b.ToTable("contracts");
        b.HasKey(x => x.Id);
        b.Property(x => x.TemplateId).HasMaxLength(64);
        b.Property(x => x.JsonPayload);
        b.Property(x => x.SignedBuyer);
        b.Property(x => x.SignedSeller);
        b.Property(x => x.SignedAt);
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasIndex(x => x.SignedAt);
    }
}

public class InspectionReportEntityConfiguration : IEntityTypeConfiguration<InspectionReport>
{
    public void Configure(EntityTypeBuilder<InspectionReport> b)
    {
        b.ToTable("inspection_reports");
        b.HasKey(x => x.Id);


        b.Property(x => x.Provider).IsRequired().HasMaxLength(80);
        b.Property(x => x.SohPct);
        b.Property(x => x.Cycles);
        b.Property(x => x.FilesJson);
        b.Property(x => x.VerifiedAt);
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasIndex(x => x.VerifiedAt);
    }
}

public class PaymentEntityConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> b)
    {
        b.ToTable("payments");
        b.HasKey(x => x.Id);
        b.Property(x => x.Method).HasConversion<int>();
        b.Property(x => x.Amount).HasPrecision(18, 2);
        b.Property(x => x.Status).HasConversion<int>();
        b.Property(x => x.TransactionRef).HasMaxLength(128);
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasIndex(x => new { x.Status, x.Method });
    }
}

public class ReviewEntityConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> b)
    {
        b.ToTable("reviews");
        b.HasKey(x => x.Id);
        b.Property(x => x.Score).IsRequired();
        b.Property(x => x.Comment).HasMaxLength(2000);
        b.Property(x => x.ImagesJson);
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasIndex(x => new { x.OrderId, x.RaterId }).IsUnique(); // 1 review per rater per order

        b.HasOne(x => x.Rater)
            .WithMany(u => u.ReviewsGiven)
            .HasForeignKey(x => x.RaterId)
            .OnDelete(DeleteBehavior.Restrict);


        b.HasOne(x => x.Ratee)
            .WithMany(u => u.ReviewsReceived)
            .HasForeignKey(x => x.RateeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class DisputeEntityConfiguration : IEntityTypeConfiguration<Dispute>
{
    public void Configure(EntityTypeBuilder<Dispute> b)
    {
        b.ToTable("disputes");
        b.HasKey(x => x.Id);
        b.Property(x => x.Reason).IsRequired().HasMaxLength(1000);
        b.Property(x => x.EvidenceJson);
        b.Property(x => x.State).HasConversion<int>();
        b.Property(x => x.ResolvedAt);
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasIndex(x => x.State);
        b.HasIndex(x => x.OpenedById);
        b.HasIndex(x => x.OrderId).IsUnique(); // one dispute active per order

        b.HasOne(x => x.OpenedBy)
            .WithMany()
            .HasForeignKey(x => x.OpenedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class FavoriteEntityConfiguration : IEntityTypeConfiguration<Favorite>
{
    public void Configure(EntityTypeBuilder<Favorite> b)
    {
        b.ToTable("favorites");
        b.HasKey(x => new { x.UserId, x.ListingId });


        b.Property(x => x.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");


        b.HasOne(x => x.User)
            .WithMany(u => u.Favorites)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);


        b.HasOne(x => x.Listing)
            .WithMany(l => l.Favorites)
            .HasForeignKey(x => x.ListingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class AuditLogEntityConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> b)
    {
        b.ToTable("audit_logs");
        b.HasKey(x => x.Id);
        b.Property(x => x.Action).IsRequired().HasMaxLength(128);
        b.Property(x => x.EntityType).IsRequired().HasMaxLength(64);
        b.Property(x => x.MetaJson);
        b.Property(x => x.At).IsRequired();
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasIndex(x => x.ActorId);
        b.HasIndex(x => new { x.EntityType, x.EntityId });
        b.HasIndex(x => x.At);

        b.HasOne(x => x.Actor)
            .WithMany(u => u.AuditLogs)
            .HasForeignKey(x => x.ActorId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}