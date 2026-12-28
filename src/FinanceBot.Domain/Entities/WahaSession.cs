using FinanceBot.Domain.Enums;

namespace FinanceBot.Domain.Entities
{
    public class WahaSession
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public Guid AccountId { get; set; }
        public Account Account { get; set; } = null!;

        public required string Name { get; set; }
        public string? PhoneNumber { get; set; }
        public WahaSessionStatus Status { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}