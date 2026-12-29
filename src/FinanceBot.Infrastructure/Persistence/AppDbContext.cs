using FinanceBot.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceBot.Infrastructure.Persistence
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<WahaSession> WahaSessions => Set<WahaSession>();
        public DbSet<SpreadsheetBinding> SpreadsheetBindings => Set<SpreadsheetBinding>();
        public DbSet<TransactionEntry> TransactionEntries => Set<TransactionEntry>();
        public DbSet<WebhookAuditLog> WebhookAuditLogs => Set<WebhookAuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WahaSession>(e =>
            {
                e.HasIndex(x => x.Name).IsUnique();
                e.HasIndex(x => x.PhoneNumber).IsUnique();
            });

            modelBuilder.Entity<SpreadsheetBinding>(e =>
            {
                e.HasIndex(x => x.Id).IsUnique();
                e.HasIndex(x => x.SpreadsheetId).IsUnique();
            });

            modelBuilder.Entity<TransactionEntry>(e =>
            {
                e.Property(x => x.Amount).HasPrecision(18,2);
                e.HasIndex(x => new { x.SessionId, x.WahaMessageId }).IsUnique();

                // Proteção para impedir que seja utilizada outra sessão
                e.HasOne(x => x.Session).WithMany()
                    .HasForeignKey(x => new { x.SessionId, x.AccountId })
                    .HasPrincipalKey(s => new { s.Id, s.AccountId })
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<WebhookAuditLog>()
                .HasIndex(x => new { x.SessionId, x.WahaMessageId }).IsUnique();
        }
    }
}
