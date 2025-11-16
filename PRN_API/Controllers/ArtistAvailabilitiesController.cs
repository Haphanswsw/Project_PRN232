using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PRN_API.Models;

namespace PRN_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ArtistAvailabilitiesController : ControllerBase
    {
        private readonly ArtistBookingContext _context;

        public ArtistAvailabilitiesController(ArtistBookingContext context)
        {
            _context = context;
        }

        // GET: api/ArtistAvailabilities
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ArtistAvailability>>> GetArtistAvailabilities()
        {
            return await _context.ArtistAvailabilities.ToListAsync();
        }

        // GET: api/ArtistAvailabilities/artist/5
        [HttpGet("artist/{artistId}")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ArtistAvailability>>> GetAvailabilitiesByArtist(int artistId)
        {
            return await _context.ArtistAvailabilities.Where(a => a.ArtistId == artistId && !a.IsBooked).ToListAsync();
        }

        // GET: api/ArtistAvailabilities/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ArtistAvailability>> GetArtistAvailability(int id)
        {
            var artistAvailability = await _context.ArtistAvailabilities.FindAsync(id);

            if (artistAvailability == null)
            {
                return NotFound();
            }

            return artistAvailability;
        }

        // PUT: api/ArtistAvailabilities/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutArtistAvailability(int id, ArtistAvailability artistAvailability)
        {
            if (id != artistAvailability.Id)
            {
                return BadRequest();
            }

            _context.Entry(artistAvailability).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ArtistAvailabilityExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/ArtistAvailabilities
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ArtistAvailability>> PostArtistAvailability(ArtistAvailability artistAvailability)
        {
            _context.ArtistAvailabilities.Add(artistAvailability);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetArtistAvailability", new { id = artistAvailability.Id }, artistAvailability);
        }

        // DELETE: api/ArtistAvailabilities/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArtistAvailability(int id)
        {
            var artistAvailability = await _context.ArtistAvailabilities.FindAsync(id);
            if (artistAvailability == null)
            {
                return NotFound();
            }

            _context.ArtistAvailabilities.Remove(artistAvailability);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ArtistAvailabilityExists(int id)
        {
            return _context.ArtistAvailabilities.Any(e => e.Id == id);
        }
    }
}
