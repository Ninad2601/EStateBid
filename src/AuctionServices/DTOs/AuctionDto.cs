using AuctionServices.Entities;

namespace AuctionServices.DTOs
{
    public class AuctionDto
    {
        //Related to Auction entity

        public Guid Id { get; set; }
        public decimal ReservePrice { get; set; }
        public string? Seller { get; set; }
        public string? Winner { get; set; }
        public decimal SoldAmount { get; set; }
        public decimal CurrentHighBid { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public DateTime AuctionEndDate { get; set; }
        public AuctionStatus AuctionStatuses { get; set; }

        //Related to property entity (flattened - do not include navigation property to avoid cycles)
        public string ? Title { get; set; }
        public string ? Description { get; set; }
        public string ? Address { get; set; }
        public string ? State { get; set; }
        public string ? City { get; set; }
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public decimal AreaSqFt { get; set; }
        public decimal StartingPrice { get; set; }
        public string ? ImageUrl { get; set; }
    }
}
