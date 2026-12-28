namespace FinanceBot.Domain.Enums
{
    public enum WahaSessionStatus
    {
        Stopped = 0,
        Starting = 1,
        ScanQrCode = 2,
        Working = 3,
        Failed = 4
    }
}