using Microsoft.EntityFrameworkCore;
using Backend.Core.Entities;

namespace Backend.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // הגדרת הטבלאות בבסיס הנתונים
        public DbSet<Auction> Auctions { get; set; }
        public DbSet<Bid> Bids { get; set; }

        // 🌟 הוספנו את זה: מגדיר ל-DbContext לעבוד עם SQLite וליצור קובץ בשם auctions.db
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=auctions.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);




            // הגדרת קשר של אחד לרבים (מכירה אחת יכולה להכיל הרבה הצעות מחיר)
            modelBuilder.Entity<Bid>()
                .HasOne(b => b.Auction)
                .WithMany(a => a.Bids)
                .HasForeignKey(b => b.AuctionId)
                .OnDelete(DeleteBehavior.Cascade); // אם מכירה נמחקת, כל ההצעות שלה יימחקו

            // הגדרת מנגנון Concurrency (מקביליות) עבור ישות המכירה הפומבית
            // שדה זה ימנע משני משתמשים לעדכן את אותה המכירה בו זמנית עם נתונים סותרים
            modelBuilder.Entity<Auction>()
                .Property(a => a.RowVersion)
                .IsRowVersion();
        }
    }
}