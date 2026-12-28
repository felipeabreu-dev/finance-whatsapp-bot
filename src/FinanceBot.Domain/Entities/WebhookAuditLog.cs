using FinanceBot.Domain.Enums;

namespace FinanceBot.Domain.Entities
{
    public class WebhookAuditLog
    {
        public Guid Id { get; set; } = Guid.CreateVersion7();
        public Guid SessionId { get; set; }
        public WahaSession Session { get; set; } = null!;

        public required string WahaMessageId { get; set; }
        public required string Payload { get; set; }
        public ProcessingStatus Status { get; set; } = ProcessingStatus.Pending;
        public string? Error { get; set; }
        public DateTimeOffset ReceivedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? ProcessedAt { get; set; }
    }
}