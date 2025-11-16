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
    public class BookingRequest
    {
        [Required]
        public int AvailabilitySlotId { get; set; }

        [Required]
        [StringLength(100)]
        public string EventTitle { get; set; } = null!;

        [Required]
        [StringLength(200)]
        public string EventLocation { get; set; } = null!;
    }

    public class UpdateStatusRequest
    {
        [Required]
        public string Status { get; set; } = null!;
    }

    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BookingsController : ControllerBase
    {
        private readonly ArtistBookingContext _context;

        public BookingsController(ArtistBookingContext context)
        {
            _context = context;
        }

        // GET: api/Bookings
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Booking>>> GetBookings()
        {
            return await _context.Bookings.ToListAsync();
        }

        // GET: api/Bookings/my-bookings
        [HttpGet("my-bookings")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<object>>> GetMyBookings()
        {
            // Get the user ID from JWT token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int customerId))
            {
                return Unauthorized("Invalid or missing user token");
            }

            var bookings = await _context.Bookings
                .Include(b => b.Artist)
                .ThenInclude(a => a.ArtistProfile)
                .Where(b => b.CustomerId == customerId)
                .OrderByDescending(b => b.CreatedAt)
                .Select(b => new {
                    b.Id,
                    b.EventTitle,
                    b.EventLocation,
                    b.StartTime,
                    b.EndTime,
                    b.Status,
                    b.Price,
                    b.CreatedAt,
                    ArtistId = b.ArtistId,
                    ArtistProfile = b.Artist.ArtistProfile
                })
                .ToListAsync();

            // Process in memory to handle null propagating
            var result = bookings.Select(b => new {
                b.Id,
                b.EventTitle,
                b.EventLocation,
                b.StartTime,
                b.EndTime,
                b.Status,
                b.Price,
                b.CreatedAt,
                ArtistName = b.ArtistProfile?.StageName ?? "Unknown Artist",
                ArtistId = b.ArtistProfile?.Id ?? 0  // Return ProfileId for linking, not UserId!
            }).ToList();

            return result;
        }

        // GET: api/Bookings/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Booking>> GetBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
            {
                return NotFound();
            }

            return booking;
        }

        // PUT: api/Bookings/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBooking(int id, Booking booking)
        {
            if (id != booking.Id)
            {
                return BadRequest();
            }

            _context.Entry(booking).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookingExists(id))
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

        // POST: api/Bookings
        [HttpPost]
        public async Task<IActionResult> PostBooking([FromBody] BookingRequest request)
        {
            // Get the user ID from JWT token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int customerId))
            {
                return Unauthorized("Invalid or missing user token");
            }

            // Find and lock the availability slot
            var availabilitySlot = await _context.ArtistAvailabilities
                .FirstOrDefaultAsync(a => a.Id == request.AvailabilitySlotId);

            if (availabilitySlot == null)
            {
                Console.WriteLine($"[BOOKING] Availability slot {request.AvailabilitySlotId} not found");
                return NotFound("Availability slot not found");
            }

            Console.WriteLine($"[BOOKING] Found availability slot {availabilitySlot.Id}, ArtistId={availabilitySlot.ArtistId}, IsBooked={availabilitySlot.IsBooked}");

            if (availabilitySlot.IsBooked)
            {
                Console.WriteLine($"[BOOKING] Slot {availabilitySlot.Id} is already booked");
                return Conflict("This time slot is already booked");
            }

            // Get artist's price per hour - availabilitySlot.ArtistId is now ProfileId, so find the corresponding user
            var artistProfile = await _context.ArtistProfiles
                .FirstOrDefaultAsync(ap => ap.Id == availabilitySlot.ArtistId);

            if (artistProfile == null)
            {
                return NotFound("Artist profile not found");
            }

            // Calculate duration and price
            var duration = availabilitySlot.EndTime - availabilitySlot.StartTime;
            var hours = duration.TotalHours;
            var totalPrice = (decimal)hours * artistProfile.PricePerHour;

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Mark slot as booked
                    availabilitySlot.IsBooked = true;
                    _context.Entry(availabilitySlot).State = EntityState.Modified;

                    // Create the booking
                    var booking = new Booking
                    {
                        CustomerId = customerId,
                        ArtistId = artistProfile.UserId,  // ← Use UserId, not ProfileId!
                        EventTitle = request.EventTitle,
                        EventLocation = request.EventLocation,
                        StartTime = availabilitySlot.StartTime,
                        EndTime = availabilitySlot.EndTime,
                        Status = "Pending",
                        Price = totalPrice,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    _context.Bookings.Add(booking);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return CreatedAtAction("GetBooking", new { id = booking.Id }, booking);
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    return BadRequest("Failed to create booking");
                }
            }
        }

        // GET: api/Bookings/artist-bookings
        [HttpGet("artist-bookings")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<object>>> GetArtistBookings()
        {
            // Get the user ID from JWT token (artist ID)
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int artistUserId))
            {
                return Unauthorized("Invalid or missing user token");
            }

            // Get the artist's profile ID
            var artistProfile = await _context.ArtistProfiles
                .FirstOrDefaultAsync(ap => ap.UserId == artistUserId);

            if (artistProfile == null)
            {
                return BadRequest("Artist profile not found");
            }

            var bookings = await _context.Bookings
                .Where(b => b.ArtistId == artistUserId)
                .OrderByDescending(b => b.CreatedAt)
                .Select(b => new {
                    b.Id,
                    b.EventTitle,
                    b.EventLocation,
                    b.StartTime,
                    b.EndTime,
                    b.Status,
                    b.Price,
                    b.CreatedAt,
                    ArtistId = artistProfile.Id, // ← Return Profile ID for frontend navigation consistency
                    CustomerName = b.Customer.FullName ?? "Unknown Customer"
                })
                .ToListAsync();

            return bookings;
        }

        // PUT: api/Bookings/{id}/status
        [HttpPut("{id}/status")]
        [Authorize]
        public async Task<IActionResult> UpdateBookingStatus(int id, [FromBody] UpdateStatusRequest request)
        {
            // Get the user ID from JWT token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized("Invalid or missing user token");
            }

            var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == id);
            if (booking == null)
            {
                return NotFound("Booking not found");
            }

            // Check if user is the artist OR the customer of this booking
            bool isArtist = booking.ArtistId == userId; // booking.ArtistId is the User.Id of the artist
            bool isCustomer = booking.CustomerId == userId;

            if (!isArtist && !isCustomer)
            {
                return Unauthorized("Not authorized to modify this booking");
            }

            // Validate status change
            if (request.Status != "Confirmed" && request.Status != "Cancelled" &&
                request.Status != "Completed")
            {
                return BadRequest("Invalid status. Allowed: Confirmed, Cancelled, Completed");
            }

            // Business rule: Can't change status from Completed
            if (booking.Status == "Completed")
            {
                return BadRequest("Cannot change status of completed booking");
            }

            // Business rules by status and user type
            if (request.Status == "Confirmed" && !isArtist)
            {
                return BadRequest("Only artist can confirm bookings");
            }
            if (request.Status == "Completed" && !isCustomer)
            {
                return BadRequest("Only customer can mark booking as completed");
            }
            if (request.Status == "Cancelled")
            {
                // Artists can cancel confirmed bookings, customers can cancel pending ones
                if (isArtist && booking.Status != "Confirmed")
                {
                    return BadRequest("Artists can only cancel confirmed bookings");
                }
                if (isCustomer && booking.Status != "Pending")
                {
                    return BadRequest("Customers can only cancel pending bookings");
                }
            }

            booking.Status = request.Status;
            booking.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok();
        }

        // DELETE: api/Bookings/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.Id == id);
        }
    }
}
