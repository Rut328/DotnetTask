using System.Collections.Generic;

namespace Backend.DTOs
{
    public class AuctionDetailDto : AuctionDto
    {
        // רשימת ההצעות שיוצגו במסך הפרטים של המכירה
        public List<BidDto> Bids { get; set; } = new List<BidDto>();
    }
}