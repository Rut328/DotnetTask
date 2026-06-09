using Microsoft.AspNetCore.Mvc;
using Backend.Infrastructure.Services; // מאפשר לקונטרולר להכיר את ה-AuctionService
using Backend.DTOs; // מאפשר לקונטרולר להשתמש ב-DTOs שעיצבנו
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // הכתובת של הבקר בדפדפן תהיה: api/auctions
    public class AuctionsController : ControllerBase
    {
        private readonly AuctionService _auctionService;

        // הזרקה (Dependency Injection) של השירות משכבת התשתית
        public AuctionsController(AuctionService auctionService)
        {
            _auctionService = auctionService;
        }

        // ─── דרישה 1: שליפת כל המכירות (GET) ───
        // Angular יקרא לזה בכתובת: GET api/auctions
        [HttpGet]
        public async Task<ActionResult<List<AuctionDto>>> GetAuctions()
        {
            // פנייה ל-Service כדי לקבל את רשימת הישויות הגולמיות מה-DB
            var auctions = await _auctionService.GetAllAuctionsAsync();

            // המרה (Mapping) של הישויות הגולמיות ל-AuctionDto הסטרילי עבור Angular
            var auctionDtos = auctions.Select(a => new AuctionDto
            {
                Id = a.Id,
                Title = a.Title,
                StartingPrice = a.StartingPrice,
                CurrentPrice = a.CurrentPrice,
                Status = a.Status,
                EndTime = a.EndTime
            }).ToList();

            // מחזירים סטטוס 200 Ok יחד עם הרשימה המומרת
            return Ok(auctionDtos);
        }

        // ─── דרישה 2: שליפת מכירה ספציפית לפי קוד (GET עם ID) ───
        // Angular יקרא לזה בכתובת: GET api/auctions/{id} (למשל api/auctions/5)
        [HttpGet("{id}")]
        public async Task<ActionResult<AuctionDetailDto>> GetAuction(int id)
        {
            // שליפת המכירה מהשירות (כולל רשימת ההצעות שלה)
            var auction = await _auctionService.GetAuctionByIdAsync(id);

            // אם המכירה לא קיימת בבסיס הנתונים, נחזיר שגיאה 404
            if (auction == null)
                return NotFound(new { message = "המכירה הפומבית לא נמצאה" });

            // המרה ל-DTO המורכב של מסך הפרטים (כולל רשימת ההצעות)
            var detailDto = new AuctionDetailDto
            {
                Id = auction.Id,
                Title = auction.Title,
                StartingPrice = auction.StartingPrice,
                CurrentPrice = auction.CurrentPrice,
                Status = auction.Status,
                EndTime = auction.EndTime,

                // הפיכת רשימת הישויות של ה-Bids ל-BidDto עבור התצוגה
                Bids = auction.Bids.Select(b => new BidDto
                {
                    Id = b.Id,
                    UserEmail = b.UserEmail,
                    Amount = b.Amount,
                    Timestamp = b.Timestamp
                })
                .OrderByDescending(b => b.Timestamp) // מציג את ההצעה האחרונה (הכי גבוהה) למעלה
                .ToList()
            };

            return Ok(detailDto);
        }

        // ─── דרישה 2+3: הגשת הצעת מחיר חדשה (POST) ───
        // Angular ישלח אובייקט מסוג CreateBidDto לכתובת: POST api/auctions/bid
        [HttpPost("bid")]
        public async Task<IActionResult> PlaceBid([FromBody] CreateBidDto createBidDto)
        {
            try
            {
                // שליחת הנתונים ישירות ללוגיקה העסקית וההגנות שנמצאות ב-Service
                var result = await _auctionService.PlaceBidAsync(
                    createBidDto.AuctionId,
                    createBidDto.UserEmail,
                    createBidDto.Amount
                );

                if (result)
                {
                    return Ok(new { message = "הצעת המחיר התקבלה בהצלחה!" });
                }

                return BadRequest(new { message = "לא ניתן היה להוסיף את הצעת המחיר" });
            }
            catch (Exception ex)
            {
                // כאן הקונטרולר תופס את כל השגיאות שנזרקו מה-Service:
                // מכירה סגורה, מחיר נמוך מדי, או שגיאת מקביליות (Concurrency)
                // ומחזיר אותן כסטטוס 400 BadRequest עם הודעה מסודרת לאנגולר
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}