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

        // GET: api/ArtistAvailabilities/test - Test database connection
        [HttpGet("test")]
        [AllowAnonymous]
        public async Task<IActionResult> TestDatabaseConnection()
        {
            try
            {
                var count = await _context.ArtistAvailabilities.CountAsync();
                var users = await _context.Users.CountAsync();

                return Ok(new {
                    message = "Database connected successfully",
                    artistAvailabilitiesCount = count,
                    usersCount = users
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new {
                    message = "Database connection failed",
                    error = ex.Message
                });
            }
        }

        // GET: api/ArtistAvailabilities/my - Get my availabilities
        [HttpGet("my")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<object>>> GetMyAvailabilities()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized("Invalid or missing user token");
            }

            // Get artist profile ID from user ID
            var artistProfile = await _context.ArtistProfiles.FirstOrDefaultAsync(ap => ap.UserId == userId);
            if (artistProfile == null)
            {
                return BadRequest("Artist profile not found");
            }

            var profileId = artistProfile.Id;

            var availabilities = await _context.ArtistAvailabilities
                .Where(a => a.ArtistId == profileId && !a.IsBooked)
                .OrderBy(a => a.StartTime)
                .ToListAsync();

            // Return availability slots with formatted times
            var result = availabilities.Select(a => new {
                a.Id,
                a.ArtistId,
                Date = a.StartTime.ToString("yyyy-MM-dd"),
                StartTime = a.StartTime.ToString("HH:mm"),
                EndTime = a.EndTime.ToString("HH:mm"),
                a.IsBooked,
                a.CreatedAt
            });

            return Ok(result);
        }

        // POST: api/ArtistAvailabilities/my - Add new availability slot
        [HttpPost("my")]
        [Authorize]
        public async Task<ActionResult<ArtistAvailability>> AddMyAvailability([FromBody] AvailableSlotRequest request)
        {
            Console.WriteLine($"[AVAILABILITY] Received request: Date={request.Date}, StartTime={request.StartTime}, EndTime={request.EndTime}");

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                Console.WriteLine($"[AVAILABILITY] Invalid or missing user token: {userIdClaim?.Value}");
                return Unauthorized("Invalid or missing user token");
            }

            Console.WriteLine($"[AVAILABILITY] UserId from token: {userId}");

            // Get artist profile ID from user ID
            var artistProfile = await _context.ArtistProfiles.FirstOrDefaultAsync(ap => ap.UserId == userId);
            if (artistProfile == null)
            {
                Console.WriteLine($"[AVAILABILITY] Artist profile not found for user {userId}");
                return BadRequest("Artist profile not found");
            }

            var profileId = artistProfile.Id;
            Console.WriteLine($"[AVAILABILITY] Found artist profile: ProfileId={profileId}");

            // Parse date and time strings and combine them
            try
            {
                var startDateTime = DateTime.Parse($"{request.Date} {request.StartTime}");
                var endDateTime = DateTime.Parse($"{request.Date} {request.EndTime}");

                var availability = new ArtistAvailability
                {
                    ArtistId = (int)profileId,  // Store profile ID, not user ID!
                    StartTime = startDateTime,
                    EndTime = endDateTime,
                    IsBooked = false,
                    CreatedAt = DateTime.Now
                };

                Console.WriteLine($"[AVAILABILITY] Adding availability: UserId={userId}, ProfileId={profileId}, StartTime={startDateTime}, EndTime={endDateTime}");

                _context.ArtistAvailabilities.Add(availability);

                try
                {
                    var result = await _context.SaveChangesAsync();
                    Console.WriteLine($"[AVAILABILITY] SaveChanges result: {result}, New ID: {availability.Id}");

                    return CreatedAtAction("GetArtistAvailability", new { id = availability.Id }, availability);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[AVAILABILITY] Database error: {ex.Message}");
                    return StatusCode(500, new { message = "Database error occurred", error = ex.Message });
                }
            }
            catch (Exception parseEx)
            {
                Console.WriteLine($"[AVAILABILITY] Date parsing error: {parseEx.Message}");
                return BadRequest($"Invalid date/time format: {parseEx.Message}");
            }
        }

        // DELETE: api/ArtistAvailabilities/my/5 - Delete my availability
        [HttpDelete("my/{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteMyAvailability(int id)
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized("Invalid or missing user token");
            }

            // Get artist profile ID from user ID
            var artistProfile = await _context.ArtistProfiles.FirstOrDefaultAsync(ap => ap.UserId == userId);
            if (artistProfile == null)
            {
                return BadRequest("Artist profile not found");
            }

            var profileId = artistProfile.Id;

            var availability = await _context.ArtistAvailabilities.FindAsync(id);
            if (availability == null || availability.ArtistId != profileId)
            {
                return NotFound();
            }

            _context.ArtistAvailabilities.Remove(availability);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ArtistAvailabilityExists(int id)
        {
            return _context.ArtistAvailabilities.Any(e => e.Id == id);
        }
    }

    // Request models
    public class AvailableSlotRequest
    {
        public string Date { get; set; } = null!;
        public string StartTime { get; set; } = null!;
        public string EndTime { get; set; } = null!;
    }
}
