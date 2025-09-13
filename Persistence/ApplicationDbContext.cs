using Domain.Abstractions;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Persistence
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext()
        {

        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<User> ApplicationUsers { get; set; } = null!;
        public DbSet<Member> Members { get; set; } = null!;
        public DbSet<Listing> Listings { get; set; } = null!;
        public DbSet<ListingImage> ListingImages { get; set; } = null!;
        public DbSet<Auction> Auctions { get; set; } = null!;
        public DbSet<Bid> Bids { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<Escrow> Escrows { get; set; } = null!;
        public DbSet<Contract> Contracts { get; set; } = null!;
        public DbSet<InspectionReport> InspectionReports { get; set; } = null!;
        public DbSet<Payment> Payments { get; set; } = null!;
        public DbSet<Review> Reviews { get; set; } = null!;
        public DbSet<Dispute> Disputes { get; set; } = null!;
        public DbSet<Favorite> Favorites { get; set; } = null!;
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;
        private static string ConnectionString()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.db.json", optional: false, reloadOnChange: true)
                .Build();
            return config.GetConnectionString("DefaultConnection")!;
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Customize the ASP.NET Identity model and override the defaults if needed.
            // For example, you can rename the ASP.NET Identity table names and more.
            // Add your customizations after calling base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(ConnectionString(), options =>
                {
                    options.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);
                });
                optionsBuilder.EnableSensitiveDataLogging();

            }
            optionsBuilder.UseLazyLoadingProxies();
            optionsBuilder
                .UseAsyncSeeding(async (ctx, _, cancellationToken) =>
                {
                    var roles = new[] { "Admin", "User" };
                    foreach (var role in roles)
                    {
                        if (!await ctx.Set<IdentityRole>().AnyAsync(r => r.Name == role, cancellationToken))
                        {
                            await ctx.Set<IdentityRole>().AddAsync(new IdentityRole(role), cancellationToken);
                        }
                    }

                    await ctx.SaveChangesAsync(cancellationToken);
                })
                .UseSeeding((ctx, _) =>
                {
                    var roles = new[] { "Admin", "User" };
                    foreach (var role in roles)
                    {
                        if (!ctx.Set<IdentityRole>().Any(r => r.Name == role))
                        {
                            ctx.Set<IdentityRole>().Add(new IdentityRole(role));
                        }
                    }
                    ctx.SaveChanges();
                });
        }

        public override int SaveChanges()
        {
            var changedEntries = ChangeTracker.Entries()
                .Where(e => e.Entity is BaseEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));
            foreach (var entry in changedEntries)
            {
                if (entry.State == EntityState.Added)
                {
                    if (entry.Entity is BaseEntity entity)
                    {
                        entity.CreatedAt = DateTime.UtcNow;
                    }
                    if (entry.Entity is IdentityUser userEntity)
                    {
                        var user = entry.Entity as IdentityUser;
                        var userId = user!.Id;
                        var userRole = Roles.FirstOrDefault(r => r.Name == "User");
                        var roleId = userRole!.Id;
                        UserRoles.Add(new IdentityUserRole<string>
                        {
                            UserId = userId,
                            RoleId = roleId // Assigning default role, you can modify this logic as needed
                        });
                    }
                }
                else if (entry.State == EntityState.Modified)
                {
                    var entity = entry.Entity as BaseEntity;
                    entity!.UpdatedAt = DateTime.UtcNow;
                }
            }
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var changedEntries = ChangeTracker.Entries()
                .Where(e => e.Entity is BaseEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));
            foreach (var entry in changedEntries)
            {
                if (entry.State == EntityState.Added)
                {
                    if (entry.Entity is BaseEntity entity)
                    {
                        entity.CreatedAt = DateTime.UtcNow;
                    }
                    if (entry.Entity is IdentityUser userEntity)
                    {
                        var user = entry.Entity as IdentityUser;
                        var userId = user!.Id;

                        var userRole = Roles.FirstOrDefault(r => r.Name == "User");
                        var roleId = userRole!.Id;
                        UserRoles.Add(new IdentityUserRole<string>
                        {
                            UserId = userId,
                            RoleId = roleId // Assigning default role, you can modify this logic as needed
                        });
                    }
                }
                else if (entry.State == EntityState.Modified)
                {
                    var entity = entry.Entity as BaseEntity;
                    entity!.UpdatedAt = DateTime.UtcNow;
                }
            }
            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
