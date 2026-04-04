namespace AuctionServices.Entities
{
    public class Auction
    {
        public Guid Id { get; set; }
        public decimal ReservePrice { get; set; }
        public string? Seller { get; set; }
        public string? Winner { get; set; }
        public decimal SoldAmount { get; set; }
        public decimal CurrentHighBid { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime AuctionEndDate { get; set; }
        public AuctionStatus AuctionStatuses { get; set; }
        public required Property Property{ get; set; }
    }
}
