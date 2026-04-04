using AuctionServices.DTOs;
using AuctionServices.Extensions;
using AuctionServices.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace AuctionServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuctionController : ControllerBase
    {
        private readonly IAuctionRepo _auctionRepo;
        public AuctionController(IAuctionRepo auctionRepo)
        {
            _auctionRepo = auctionRepo;
        }

        [HttpGet]
        public async Task<ActionResult<List<AuctionDto>>> GetAuctions()
        {
            return Ok(await _auctionRepo.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AuctionDto>> GetAuction(Guid id)
        {
            var dto = await _auctionRepo.GetByIdAsync(id);
            if (dto is null) return NotFound();
            return Ok(dto);
        }

        [HttpPost()]
        public async Task<ActionResult<AuctionDto>> CreateAuction(CreateAuctionDto dto)
        {
            var auction = dto.ToAuctionEntity();
            _auctionRepo.AddAuction(auction);
            var result = await _auctionRepo.SaveChangesAsync();

            if (!result) return BadRequest("Unable to create new auction");
            return CreatedAtAction(nameof(GetAuction), new { id = auction.Id }, auction.ToAuctionDto());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuctionAsync(Guid id, UpdateAuctionDto dto)
        {
            var auction = await _auctionRepo.GetAuctionByIdAsync(id);
            if (auction == null) return NotFound("Auction not found");
            auction.ToUpdateAuction(dto);
            await _auctionRepo.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuctionAsync(Guid id)
        {
            var auction = await _auctionRepo.GetAuctionByIdAsync(id);
            if (auction == null) return NotFound("Auction not found");
            _auctionRepo.RemoveAuction(auction);
            await _auctionRepo.SaveChangesAsync();
            return Ok();

        }
    }
}
