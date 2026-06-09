using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace Backend.Core.Entities
{
    public class Auction
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal StartingPrice { get; set; }
        public decimal CurrentPrice { get; set; }
        public string Status { get; set; } = "Active"; // Active / Closed
        public DateTime EndTime { get; set; }

        // קשר לישות של הצעות המחיר
        public ICollection<Bid> Bids { get; set; } = new List<Bid>();

        // RowVersion - מנגנון הגנה מפני מקביליות (Optimistic Concurrency) ברמת ה-DB
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}