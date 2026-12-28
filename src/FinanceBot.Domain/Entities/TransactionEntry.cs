using FinanceBot.Domain.Enums;

namespace FinanceBot.Domain.Entities
{
    public class TransactionEntry
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public Guid AccountId { get; set; }
        public Account Account { get; set; } = null!;
        public Guid SessionId { get; set; }
        public WahaSession Session { get; set; } = null!;

        public required string WahaMessageId { get; set; }
        public required TransactionType Type { get; set; }
        public required decimal Amount { get; set; }
        public required string Description { get; set; }
        public string? Category { get; set; }
        public required DateOnly OcurredOn { get; set; }

        public DateTimeOffset? SyncedAt { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}