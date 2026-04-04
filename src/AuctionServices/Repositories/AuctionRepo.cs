using AuctionServices.Data;
using AuctionServices.DTOs;
using AuctionServices.Entities;
using AuctionServices.Extensions;
using Microsoft.EntityFrameworkCore;

namespace AuctionServices.Repositories
{
    public class AuctionRepo : IAuctionRepo
    {
        private readonly ApplicationDbContext _context;
        public AuctionRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public void AddAuction(Auction auction)
        {
           _context.Auctions.Add(auction);
        }

        public async Task<List<AuctionDto>> GetAllAsync()
        {
            var auctions = await _context.Auctions.Include(x => x.Property).ToListAsync();
            return auctions.Select(x =>x.ToAuctionDto()).ToList();
        }

        public async Task<Auction?> GetAuctionByIdAsync(Guid id)
        {
            return await _context.Auctions.Include(x => x.Property).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<AuctionDto?> GetByIdAsync(Guid id)
        {
           var auction = await _context.Auctions.Include(x => x.Property).FirstOrDefaultAsync(x => x.Id == id);
            if (auction is null) return null;
            return auction.ToAuctionDto();
        }

        public void RemoveAuction(Auction auction)
        {
            _context.Auctions.Remove(auction);
        }

        public async Task<bool> SaveChangesAsync()
        {
           return await _context.SaveChangesAsync() > 0;
        }
    }
}
