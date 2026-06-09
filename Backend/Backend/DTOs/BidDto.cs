namespace Backend.DTOs
{
    public class BidDto
    {
        public int Id { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
