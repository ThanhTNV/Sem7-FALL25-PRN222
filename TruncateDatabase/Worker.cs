using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TruncateDatabase
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IHostApplicationLifetime _lifetime;

        public Worker(ILogger<Worker> logger, IHostApplicationLifetime lifetime)
        {
            _logger = logger;
            _lifetime = lifetime;
        }

        private static string GetConnectionString()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.db.json", optional: false, reloadOnChange: true)
                .Build();
            return config.GetConnectionString("DefaultConnection")!;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var connectionString = GetConnectionString();

            var options = new DbContextOptionsBuilder<Persistence.ApplicationDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            var tablesInDeleteOrder = new[]
            {
                // --- ASP.NET Identity dependents ---
                "AspNetUserTokens",
                "AspNetUserLogins",
                "AspNetUserClaims",
                "AspNetUserRoles",
                "AspNetRoleClaims",

                // --- Domain dependents ---
                "favorites",
                "reviews",
                "payments",
                "disputes",
                "contracts",
                "bids",
                "listing_images",
                "inspection_reports",
                "orders",
                "auctions",

                // --- Principals ---
                "listings",
                "members",
                "audit_logs",
                "escrows",
                "domain_users",

                // --- ASP.NET Identity roots ---
                "AspNetUsers",
                "AspNetRoles"
            };

            await using var db = new Persistence.ApplicationDbContext(options);
            db.Database.SetCommandTimeout(120);

            await using var tx = await db.Database.BeginTransactionAsync(stoppingToken);

            try
            {
                foreach (var tbl in tablesInDeleteOrder)
                {
                    // Qualify with dbo. Adjust schema if yours differs.
                    var fullName = $"[dbo].[{tbl}]";

                    // Delete all rows
                    var deleteSql = $"DELETE FROM {fullName};";
                    var rows = await db.Database.ExecuteSqlRawAsync(deleteSql, cancellationToken: stoppingToken);

                    // Conditionally reseed identity if present
                    var reseedSql = $@"
IF EXISTS (
    SELECT 1
    FROM sys.identity_columns ic
    WHERE ic.[object_id] = OBJECT_ID(N'{fullName}')
)
BEGIN
    DBCC CHECKIDENT ('{fullName}', RESEED, 0);
END";
                    await db.Database.ExecuteSqlRawAsync(reseedSql, cancellationToken: stoppingToken);

                    _logger.LogInformation("Deleted {Rows} rows from {Table}{Reseed}.",
                        rows, tbl, " (reseeded if identity)");
                }

                await tx.CommitAsync(stoppingToken);
                _logger.LogInformation("Database delete/reset completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database delete/reset failed. Rolling back.");
                await tx.RollbackAsync(stoppingToken);
                throw;
            }
            finally
            {
                await db.DisposeAsync();
                _lifetime.StopApplication();
            }
        }
    }
}
