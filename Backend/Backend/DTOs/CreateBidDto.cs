namespace Backend.DTOs
{
    public class CreateBidDto
    {
        public int AuctionId { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
