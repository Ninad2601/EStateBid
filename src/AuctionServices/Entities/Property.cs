namespace AuctionServices.Entities
{
    public class Property
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public decimal AreaSqFt { get; set; }
        public decimal StartingPrice { get; set; }
        public string ImageUrl { get; set; }
        public Guid AuctionId { get; set; }
        public Auction? Auction { get; set; }

    }
}