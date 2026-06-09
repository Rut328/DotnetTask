using System;

namespace Backend.DTOs
{
    public class AuctionDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal StartingPrice { get; set; }
        public decimal CurrentPrice { get; set; }
        public string Status { get; set; } = "Active";
        public DateTime EndTime { get; set; }

        // כאן ה-Angular יקבל את הזמן שנותר בשניות, ויוכל להציג טיימר בקלות
        public double SecondsRemaining => (EndTime - DateTime.UtcNow).TotalSeconds > 0
            ? (EndTime - DateTime.UtcNow).TotalSeconds
            : 0;
    }
}