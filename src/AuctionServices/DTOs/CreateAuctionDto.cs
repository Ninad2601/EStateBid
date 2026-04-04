using AuctionServices.Entities;

namespace AuctionServices.DTOs
{
    public class CreateAuctionDto
    {
        public decimal ReservePrice { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime AuctionEndDate { get; set; }
        public AuctionStatus AuctionStatuses { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public decimal AreaSqFt { get; set; }
        public string? ImageUrl { get; set; }

    }
}