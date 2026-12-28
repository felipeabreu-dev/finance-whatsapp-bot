namespace FinanceBot.Domain.Entities
{
    public class SpreadsheetBinding
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public Guid AccountId { get; set; }
        public Account Account { get; set; } = null!;

        public required string SpreadsheetId { get; set; }
        public required string SheetName { get; set; }
        public required string VerificationCode { get; set; }
        public DateTimeOffset? VerifiedAt { get; set; } // Só sincroniza caso esteja verificado
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}