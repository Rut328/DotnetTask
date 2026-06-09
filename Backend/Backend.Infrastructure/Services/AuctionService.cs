using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR; // נוסף
using Backend.Core.Entities;
using Backend.Infrastructure;
using Backend.Core.Hubs;
namespace Backend.Infrastructure.Services
{
    public class AuctionService
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<AuctionHub> _hubContext; // נוסף

        // הוספנו את ה-hubContext לקונסטרקטור
        public AuctionService(AppDbContext context, IHubContext<AuctionHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        // דרישה 1: שליפת כל המכירות עבור מסך הרשימה
        public async Task<List<Auction>> GetAllAuctionsAsync()
        {
            return await _context.Auctions.ToListAsync();
        }

        // דרישה 2: שליפת מכירה ספציפית כולל הצעות המחיר שלה עבור מסך הפרטים
        public async Task<Auction?> GetAuctionByIdAsync(int id)
        {
            return await _context.Auctions
                .Include(a => a.Bids)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        // דרישה 2 + 3: הגשת הצעת מחיר, הגנות מפני הצעות לא תקינות, וטיפול במקביליות (Concurrency)!
        public async Task<bool> PlaceBidAsync(int auctionId, string userEmail, decimal amount)
        {
            // 1. שליפת המכירה הנוכחית מה-DB
            var auction = await _context.Auctions.FirstOrDefaultAsync(a => a.Id == auctionId);

            if (auction == null)
                throw new Exception("המכירה הפומבית לא קיימת!");

            // דרישה פונקציונלית: מניעת הצעות לאחר סיום המכירה
            if (auction.Status != "Active" || auction.EndTime <= DateTime.UtcNow)
            {
                throw new Exception("המכירה הפומבית הזו כבר נסגרה! לא ניתן להגיש הצעות.");
            }

            // דרישה פונקציונלית: מניעת הצעות נמוכות או שוות למחיר הנוכחי/התחלתי
            decimal minimumRequired = Math.Max(auction.StartingPrice, auction.CurrentPrice);
            if (amount <= minimumRequired)
            {
                throw new Exception($"הצעת המחיר חייבת להיות גבוהה מהמחיר הנוכחי ({minimumRequired} ש\"ח)!");
            }

            // 2. יצירת ישות ההצעה החדשה
            var bid = new Bid
            {
                AuctionId = auctionId,
                UserEmail = userEmail,
                Amount = amount,
                Timestamp = DateTime.UtcNow
            };

            // 3. עדכון המחיר הגבוה ביותר בישות המכירה
            auction.CurrentPrice = amount;

            _context.Bids.Add(bid);

            try
            {
                // שמירה בבסיס הנתונים: כאן ה-EF בודק את ה-RowVersion!
                await _context.SaveChangesAsync();

                // 🌟 עדכון בזמן אמת לכל המשתמשים המחוברים דרך SignalR
                await _hubContext.Clients.All.SendAsync("ReceiveBidUpdate", auctionId, amount);

                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                // טיפול במקביליות (Concurrency)!
                throw new Exception("אופס! מישהו אחר הציע הצעה גבוהה יותר בשבריר השנייה הזה. רענן את העמוד ונסה שוב.");
            }
        }
    }
}