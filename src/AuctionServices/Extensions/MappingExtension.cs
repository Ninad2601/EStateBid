using System;
using AuctionServices.Entities;
using AuctionServices.DTOs;
namespace AuctionServices.Extensions
{
    public static class MappingExtension
    {
        public static AuctionDto ToAuctionDto(this Auction auction)
        {

            return new AuctionDto
            {
                Id = auction.Id,
                ReservePrice = auction.ReservePrice,
                Seller = auction.Seller,
                Winner = auction.Winner,
                SoldAmount = auction.SoldAmount,
                CreatedAt = auction.CreatedAt,
                UpdatedAt = auction.UpdatedAt,
                CurrentHighBid = auction.CurrentHighBid,
                AuctionEndDate = auction.AuctionEndDate,
                AuctionStatuses = auction.AuctionStatuses,

                Title = auction.Property?.Title,
                Description = auction.Property?.Description,
                Address = auction.Property?.Address,
                City = auction.Property?.City,
                State = auction.Property?.State,
                Bedrooms = auction.Property?.Bedrooms ?? 0,
                Bathrooms = auction.Property?.Bathrooms ?? 0,
                AreaSqFt = auction.Property?.AreaSqFt ?? 0,
                ImageUrl = auction.Property?.ImageUrl
            };
        }

        public static Auction ToAuctionEntity(this CreateAuctionDto createAuction)
        {

            return new Auction
            {
                ReservePrice = createAuction.ReservePrice,
                AuctionEndDate = createAuction.AuctionEndDate,
                AuctionStatuses = createAuction.AuctionStatuses,
                Property = new Property
                {
                    Title = createAuction.Title,
                    Description = createAuction.Description,
                    Address = createAuction.Address,
                    City = createAuction.City,
                    State = createAuction.State,
                    Bedrooms = createAuction.Bedrooms,
                    Bathrooms = createAuction.Bathrooms,
                    AreaSqFt = createAuction.AreaSqFt,
                    ImageUrl = createAuction.ImageUrl,
                    StartingPrice = createAuction.ReservePrice
                }
                
            };
        }

        public static void ToUpdateAuction(this Auction auction, UpdateAuctionDto dto)
        {
            auction.UpdatedAt = DateTime.UtcNow;
            auction.Property.Title = dto.Title ?? auction.Property.Title;
            auction.Property.Description = dto.Description ?? auction.Property.Description;
            auction.Property.Address = dto.Address ?? auction.Property.Address;
            auction.Property.City = dto.City ?? auction.Property.City;
            auction.Property.State = dto.State ?? auction.Property.State;
            auction.Property.Bedrooms = dto.Bedrooms;
            auction.Property.Bathrooms = dto.Bathrooms;
            auction.Property.AreaSqFt = dto.AreaSqFt;
            auction.Property.ImageUrl = dto.ImageUrl ?? string.Empty;
        }


    }
}
