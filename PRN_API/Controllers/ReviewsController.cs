using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PRN_API.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace PRN_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReviewsController : ControllerBase
    {
        private readonly ArtistBookingContext _context;

        public ReviewsController(ArtistBookingContext context)
        {
            _context = context;
        }

        // GET: api/Reviews
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Review>>> GetReviews()
        {
            return await _context.Reviews.ToListAsync();
        }

        // GET: api/Reviews/artist/5
        [HttpGet("artist/{artistId}")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Review>>> GetReviewsByArtist(int artistId)
        {
            return await _context.Reviews
                .Include(r => r.Customer)
                .Where(r => r.ArtistId == artistId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        // GET: api/Reviews/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Review>> GetReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);

            if (review == null)
            {
                return NotFound();
            }

            return review;
        }

        // PUT: api/Reviews/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutReview(int id, Review review)
        {
            if (id != review.Id)
            {
                return BadRequest();
            }

            _context.Entry(review).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReviewExists(id))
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

        // POST: api/Reviews
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Review>> PostReview(Review review)
        {
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetReview", new { id = review.Id }, review);
        }

        // DELETE: api/Reviews/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null)
            {
                return NotFound();
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Reviews/my-reviews
        [HttpGet("my-reviews")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<object>>> GetMyReviews()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized("Invalid or missing user token");
            }

            var reviews = await _context.Reviews
                .Include(r => r.Customer)
                .Include(r => r.Artist)
                .ThenInclude(a => a.ArtistProfile)
                .Where(r => r.CustomerId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new {
                    r.Id,
                    r.Rating,
                    r.Comment,
                    r.CreatedAt,
                    r.BookingId,
                    ArtistName = r.Artist.ArtistProfile != null ? r.Artist.ArtistProfile.StageName : r.Artist.FullName
                })
                .ToListAsync();

            return Ok(reviews);
        }

        // POST: api/Reviews/create
        [HttpPost("create")]
        [Authorize]
        public async Task<IActionResult> CreateReview([FromBody] CreateReviewRequest request)
        {
            Console.WriteLine($"[REVIEW] Creating review for booking {request.BookingId}");

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized("Invalid or missing user token");
            }

            // Find the booking and verify ownership
            var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == request.BookingId);
            if (booking == null)
            {
                return NotFound("Booking not found");
            }

            if (booking.CustomerId != userId)
            {
                return Forbid("You can only review your own bookings");
            }

            if (booking.Status != "Completed")
            {
                return BadRequest("Can only review completed bookings");
            }

            // Check if review already exists for this booking
            var existingReview = await _context.Reviews.FirstOrDefaultAsync(r => r.BookingId == request.BookingId);
            if (existingReview != null)
            {
                return BadRequest("Review already exists for this booking");
            }

            var review = new Review
            {
                CustomerId = userId,
                ArtistId = booking.ArtistId,
                BookingId = request.BookingId,
                Rating = (byte)request.Rating,
                Comment = request.Comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review);

            try
            {
                await _context.SaveChangesAsync();
                Console.WriteLine($"[REVIEW] Review created: ID={review.Id}");

                return CreatedAtAction("GetReview", new { id = review.Id }, review);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[REVIEW] Database error: {ex.Message}");
                return StatusCode(500, new { message = "Database error occurred", error = ex.Message });
            }
        }

        private bool ReviewExists(int id)
        {
            return _context.Reviews.Any(e => e.Id == id);
        }
    }

    // Request/Response models
    public class CreateReviewRequest
    {
        [Required]
        public int BookingId { get; set; }

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [StringLength(1000)]
        public string Comment { get; set; } = null!;
    }
}
