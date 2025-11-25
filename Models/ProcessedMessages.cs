namespace SunShop.Grpc.Orders.Models
{
    public class ProcessedMessages
    {
        public string MessageId { get; set; } = string.Empty;
        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    }
}
