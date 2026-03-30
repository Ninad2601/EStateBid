using System;
using System.Collections.Generic;
using System.Linq;
using AuctionServices.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuctionServices.Data
{
    public class DbInitializer
    {
        public static void Initialize(WebApplication application)
        {
            using var scope = application.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            SeedAuctionData(context);
        }

        private static void SeedAuctionData(ApplicationDbContext context)
        {
            if (context.Auctions.Any()) return;

            var auctions = new List<Auction>
            {
                new Auction {
                    Id = Guid.Parse("d3b07384-d9f1-4a6b-8a1a-111111111111"),
                    ReservePrice = 250000.00m,
                    Seller = "EstateOwners Ltd",
                    Winner = null,
                    SoldAmount = 0.00m,
                    CurrentHighBid = 260000.00m,
                    CreatedAt = DateTime.Parse("2026-02-01T09:30:00Z"),
                    UpdatedAt = DateTime.Parse("2026-02-25T12:00:00Z"),
                    AuctionEndDate = DateTime.Parse("2026-03-10T17:00:00Z"),
                    AuctionStatuses = AuctionStatus.Live,
                    Property = new Property {
                        Id = Guid.Parse("a1111111-2222-3333-4444-555555555555"),
                        AuctionId = Guid.Parse("d3b07384-d9f1-4a6b-8a1a-111111111111"),
                        Title = "Sunny 3BR Family Home",
                        Description = "Well maintained 3 bedroom, 2 bathroom family home with large garden.",
                        Address = "12 Maple Street",
                        State = "CA",
                        City = "San Diego",
                        Bedrooms = 3,
                        Bathrooms = 2,
                        AreaSqFt = 1400.50m,
                        StartingPrice = 240000.00m,
                        ImageUrl = "https://example.com/images/property1.jpg"
                    }
                },
                new Auction {
                    Id = Guid.Parse("e4b0c2f1-5b6a-48f0-9b2b-222222222222"),
                    ReservePrice = 150000.00m,
                    Seller = "QuickSell Inc",
                    Winner = "john.doe@example.com",
                    SoldAmount = 165000.00m,
                    CurrentHighBid = 165000.00m,
                    CreatedAt = DateTime.Parse("2025-11-15T10:00:00Z"),
                    UpdatedAt = DateTime.Parse("2025-12-01T15:20:00Z"),
                    AuctionEndDate = DateTime.Parse("2025-12-01T15:00:00Z"),
                    AuctionStatuses = AuctionStatus.Ended,
                    Property = new Property {
                        Id = Guid.Parse("b2222222-3333-4444-5555-666666666666"),
                        AuctionId = Guid.Parse("e4b0c2f1-5b6a-48f0-9b2b-222222222222"),
                        Title = "Downtown Studio Apartment",
                        Description = "Compact studio in the city centre, close to transport links.",
                        Address = "45 Central Ave",
                        State = "NY",
                        City = "New York",
                        Bedrooms = 0,
                        Bathrooms = 1,
                        AreaSqFt = 420.00m,
                        StartingPrice = 120000.00m,
                        ImageUrl = "https://example.com/images/property2.jpg"
                    }
                },
                new Auction {
                    Id = Guid.Parse("f5c1d3a2-6c7b-49e1-8c3c-333333333333"),
                    ReservePrice = 320000.00m,
                    Seller = "PrimeProperties",
                    Winner = null,
                    SoldAmount = 0.00m,
                    CurrentHighBid = 285000.00m,
                    CreatedAt = DateTime.Parse("2026-01-10T08:15:00Z"),
                    UpdatedAt = DateTime.Parse("2026-02-20T11:45:00Z"),
                    AuctionEndDate = DateTime.Parse("2026-04-01T18:00:00Z"),
                    AuctionStatuses = AuctionStatus.Upcoming,
                    Property = new Property {
                        Id = Guid.Parse("c3333333-4444-5555-6666-777777777777"),
                        AuctionId = Guid.Parse("f5c1d3a2-6c7b-49e1-8c3c-333333333333"),
                        Title = "Suburban 4BR with Garage",
                        Description = "Spacious 4 bedroom home with attached garage and backyard.",
                        Address = "98 Oak Lane",
                        State = "TX",
                        City = "Austin",
                        Bedrooms = 4,
                        Bathrooms = 3,
                        AreaSqFt = 2200.00m,
                        StartingPrice = 300000.00m,
                        ImageUrl = "https://example.com/images/property3.jpg"
                    }
                },
                new Auction {
                    Id = Guid.Parse("a6d2e4b3-7d8c-50f2-9d4d-444444444444"),
                    ReservePrice = 85000.00m,
                    Seller = "EstateOwners Ltd",
                    Winner = null,
                    SoldAmount = 0.00m,
                    CurrentHighBid = 90000.00m,
                    CreatedAt = DateTime.Parse("2026-02-05T14:00:00Z"),
                    UpdatedAt = DateTime.Parse("2026-02-26T09:30:00Z"),
                    AuctionEndDate = DateTime.Parse("2026-03-05T12:00:00Z"),
                    AuctionStatuses = AuctionStatus.Live,
                    Property = new Property {
                        Id = Guid.Parse("d4444444-5555-6666-7777-888888888888"),
                        AuctionId = Guid.Parse("a6d2e4b3-7d8c-50f2-9d4d-444444444444"),
                        Title = "Cozy Bungalow",
                        Description = "Single-story bungalow ideal for retirees or small families.",
                        Address = "7 Pine Road",
                        State = "FL",
                        City = "Tampa",
                        Bedrooms = 2,
                        Bathrooms = 1,
                        AreaSqFt = 900.00m,
                        StartingPrice = 80000.00m,
                        ImageUrl = "https://example.com/images/property4.jpg"
                    }
                },
                new Auction {
                    Id = Guid.Parse("b7e3f5c4-8e9d-4163-0e5e-555555555555"),
                    ReservePrice = 475000.00m,
                    Seller = "LuxuryEstates",
                    Winner = "alice.smith@example.com",
                    SoldAmount = 500000.00m,
                    CurrentHighBid = 500000.00m,
                    CreatedAt = DateTime.Parse("2025-09-01T09:00:00Z"),
                    UpdatedAt = DateTime.Parse("2025-10-01T16:00:00Z"),
                    AuctionEndDate = DateTime.Parse("2025-10-01T16:00:00Z"),
                    AuctionStatuses = AuctionStatus.Ended,
                    Property = new Property {
                        Id = Guid.Parse("e5555555-6666-7777-8888-999999999999"),
                        AuctionId = Guid.Parse("b7e3f5c4-8e9d-4163-0e5e-555555555555"),
                        Title = "Modern 5BR Villa",
                        Description = "High-end modern villa with pool and sea view.",
                        Address = "1 Ocean Drive",
                        State = "CA",
                        City = "Malibu",
                        Bedrooms = 5,
                        Bathrooms = 5,
                        AreaSqFt = 4200.00m,
                        StartingPrice = 450000.00m,
                        ImageUrl = "https://example.com/images/property5.jpg"
                    }
                },
                new Auction {
                    Id = Guid.Parse("c8f4a6d5-9f0e-4274-1f6f-666666666666"),
                    ReservePrice = 195000.00m,
                    Seller = "GreenAcres",
                    Winner = null,
                    SoldAmount = 0.00m,
                    CurrentHighBid = 198000.00m,
                    CreatedAt = DateTime.Parse("2026-01-20T07:45:00Z"),
                    UpdatedAt = DateTime.Parse("2026-02-28T10:10:00Z"),
                    AuctionEndDate = DateTime.Parse("2026-03-20T18:30:00Z"),
                    AuctionStatuses = AuctionStatus.Live,
                    Property = new Property {
                        Id = Guid.Parse("f6666666-7777-8888-9999-000000000000"),
                        AuctionId = Guid.Parse("c8f4a6d5-9f0e-4274-1f6f-666666666666"),
                        Title = "Ranch Style Home",
                        Description = "Large plot with a ranch-style house and outbuildings.",
                        Address = "300 Country Road",
                        State = "CO",
                        City = "Boulder",
                        Bedrooms = 3,
                        Bathrooms = 2,
                        AreaSqFt = 1800.00m,
                        StartingPrice = 170000.00m,
                        ImageUrl = "https://example.com/images/property6.jpg"
                    }
                },
                new Auction {
                    Id = Guid.Parse("d9a5b7e6-0b1f-4385-2a7a-777777777777"),
                    ReservePrice = 60000.00m,
                    Seller = "QuickSell Inc",
                    Winner = "michael.brown@example.com",
                    SoldAmount = 72000.00m,
                    CurrentHighBid = 72000.00m,
                    CreatedAt = DateTime.Parse("2025-06-12T11:20:00Z"),
                    UpdatedAt = DateTime.Parse("2025-07-01T13:50:00Z"),
                    AuctionEndDate = DateTime.Parse("2025-07-01T13:00:00Z"),
                    AuctionStatuses = AuctionStatus.Ended,
                    Property = new Property {
                        Id = Guid.Parse("a7777777-8888-9999-0000-111111111111"),
                        AuctionId = Guid.Parse("d9a5b7e6-0b1f-4385-2a7a-777777777777"),
                        Title = "Starter Home",
                        Description = "Affordable starter home close to schools and shops.",
                        Address = "22 Elm Street",
                        State = "OH",
                        City = "Cleveland",
                        Bedrooms = 2,
                        Bathrooms = 1,
                        AreaSqFt = 850.00m,
                        StartingPrice = 55000.00m,
                        ImageUrl = "https://example.com/images/property7.jpg"
                    }
                },
                new Auction {
                    Id = Guid.Parse("e0b6c8f7-1b2a-4496-3b8b-888888888888"),
                    ReservePrice = 285000.00m,
                    Seller = "NeighborhoodHomes",
                    Winner = null,
                    SoldAmount = 0.00m,
                    CurrentHighBid = 290000.00m,
                    CreatedAt = DateTime.Parse("2026-02-12T10:10:00Z"),
                    UpdatedAt = DateTime.Parse("2026-02-27T14:40:00Z"),
                    AuctionEndDate = DateTime.Parse("2026-03-15T19:00:00Z"),
                    AuctionStatuses = AuctionStatus.Live,
                    Property = new Property {
                        Id = Guid.Parse("b8888888-9999-0000-1111-222222222222"),
                        AuctionId = Guid.Parse("e0b6c8f7-1b2a-4496-3b8b-888888888888"),
                        Title = "Townhouse With Patio",
                        Description = "Three-level townhouse with private patio and garage.",
                        Address = "56 River Walk",
                        State = "IL",
                        City = "Chicago",
                        Bedrooms = 3,
                        Bathrooms = 2,
                        AreaSqFt = 1500.00m,
                        StartingPrice = 260000.00m,
                        ImageUrl = "https://example.com/images/property8.jpg"
                    }
                },
                new Auction {
                    Id = Guid.Parse("f1c7d9a8-2c3b-4507-4c9c-999999999999"),
                    ReservePrice = 420000.00m,
                    Seller = "LuxuryEstates",
                    Winner = null,
                    SoldAmount = 0.00m,
                    CurrentHighBid = 410000.00m,
                    CreatedAt = DateTime.Parse("2026-01-05T12:00:00Z"),
                    UpdatedAt = DateTime.Parse("2026-02-22T09:00:00Z"),
                    AuctionEndDate = DateTime.Parse("2026-04-10T17:30:00Z"),
                    AuctionStatuses = AuctionStatus.Upcoming,
                    Property = new Property {
                        Id = Guid.Parse("c9999999-0000-1111-2222-333333333333"),
                        AuctionId = Guid.Parse("f1c7d9a8-2c3b-4507-4c9c-999999999999"),
                        Title = "Penthouse Suite",
                        Description = "Luxury penthouse with skyline views and concierge service.",
                        Address = "200 Highrise Blvd",
                        State = "NY",
                        City = "New York",
                        Bedrooms = 3,
                        Bathrooms = 3,
                        AreaSqFt = 2100.00m,
                        StartingPrice = 390000.00m,
                        ImageUrl = "https://example.com/images/property9.jpg"
                    }
                },
                new Auction {
                    Id = Guid.Parse("a2d8e0b9-3d4c-4618-5d0d-101010101010"),
                    ReservePrice = 130000.00m,
                    Seller = "GreenAcres",
                    Winner = null,
                    SoldAmount = 0.00m,
                    CurrentHighBid = 135000.00m,
                    CreatedAt = DateTime.Parse("2026-02-18T11:30:00Z"),
                    UpdatedAt = DateTime.Parse("2026-02-28T11:30:00Z"),
                    AuctionEndDate = DateTime.Parse("2026-03-22T16:00:00Z"),
                    AuctionStatuses = AuctionStatus.Live,
                    Property = new Property {
                        Id = Guid.Parse("d1010101-1212-1313-1414-151515151515"),
                        AuctionId = Guid.Parse("a2d8e0b9-3d4c-4618-5d0d-101010101010"),
                        Title = "Cottage Near Lake",
                        Description = "Charming 2 bedroom cottage with lake access.",
                        Address = "9 Lakeview Terrace",
                        State = "MI",
                        City = "Traverse City",
                        Bedrooms = 2,
                        Bathrooms = 1,
                        AreaSqFt = 980.00m,
                        StartingPrice = 120000.00m,
                        ImageUrl = "https://example.com/images/property10.jpg"
                    }
                },
                new Auction {
                    Id = Guid.Parse("b3e9f1c0-4e5d-4729-6e1e-121212121212"),
                    ReservePrice = 99000.00m,
                    Seller = "NeighborhoodHomes",
                    Winner = null,
                    SoldAmount = 0.00m,
                    CurrentHighBid = 102000.00m,
                    CreatedAt = DateTime.Parse("2026-02-20T09:40:00Z"),
                    UpdatedAt = DateTime.Parse("2026-02-28T12:00:00Z"),
                    AuctionEndDate = DateTime.Parse("2026-03-12T14:00:00Z"),
                    AuctionStatuses = AuctionStatus.Live,
                    Property = new Property {
                        Id = Guid.Parse("e1212121-2323-2424-2525-262626262626"),
                        AuctionId = Guid.Parse("b3e9f1c0-4e5d-4729-6e1e-121212121212"),
                        Title = "Remodeled Townhome",
                        Description = "Recently remodeled 2 bedroom townhome in quiet neighborhood.",
                        Address = "14 Birch Court",
                        State = "WA",
                        City = "Seattle",
                        Bedrooms = 2,
                        Bathrooms = 2,
                        AreaSqFt = 1100.00m,
                        StartingPrice = 95000.00m,
                        ImageUrl = "https://example.com/images/property11.jpg"
                    }
                },
                new Auction {
                    Id = Guid.Parse("c4f0a2d1-5f6e-4830-7f2f-131313131313"),
                    ReservePrice = 220000.00m,
                    Seller = "EstateOwners Ltd",
                    Winner = null,
                    SoldAmount = 0.00m,
                    CurrentHighBid = 225000.00m,
                    CreatedAt = DateTime.Parse("2026-02-22T13:25:00Z"),
                    UpdatedAt = DateTime.Parse("2026-02-28T13:25:00Z"),
                    AuctionEndDate = DateTime.Parse("2026-03-25T17:45:00Z"),
                    AuctionStatuses = AuctionStatus.Live,
                    Property = new Property {
                        Id = Guid.Parse("f1313131-3232-3333-3434-353535353535"),
                        AuctionId = Guid.Parse("c4f0a2d1-5f6e-4830-7f2f-131313131313"),
                        Title = "Brick Colonial",
                        Description = "Classic colonial-style home with formal dining and study.",
                        Address = "77 Walnut Street",
                        State = "MA",
                        City = "Boston",
                        Bedrooms = 4,
                        Bathrooms = 2,
                        AreaSqFt = 2000.00m,
                        StartingPrice = 200000.00m,
                        ImageUrl = "https://example.com/images/property12.jpg"
                    }
                }
            };

            context.Auctions.AddRange(auctions);
            context.SaveChanges();
        }
    }
}