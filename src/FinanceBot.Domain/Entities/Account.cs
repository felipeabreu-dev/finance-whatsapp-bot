namespace FinanceBot.Domain.Entities
{
    public class Account
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public required string Name { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        public ICollection<WahaSession> Sessions { get; set; } = [];
        public ICollection<TransactionEntry> Transactions { get; set; } = [];
        public SpreadsheetBinding? Spreadsheet { get; set; }
    }
}