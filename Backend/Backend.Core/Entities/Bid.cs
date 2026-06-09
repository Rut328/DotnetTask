using System;

namespace Backend.Core.Entities
{
    public class Bid
    {
        public int Id { get; set; }
        public int AuctionId { get; set; }
        public string UserEmail { get; set; } = string.Empty; // מזהה המשתמש שהציע
        public decimal Amount { get; set; }
        public DateTime Timestamp { get; set; }

        // ניווט חזרה לישות המכירה
        public Auction? Auction { get; set; }
    }
}