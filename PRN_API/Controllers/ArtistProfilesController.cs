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
    public class ArtistProfilesController : ControllerBase
    {
        private readonly ArtistBookingContext _context;

        public ArtistProfilesController(ArtistBookingContext context)
        {
            _context = context;
        }

        // GET: api/ArtistProfiles
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<object>>> GetArtistProfiles()
        {
            var artistProfiles = await (from ap in _context.ArtistProfiles
                                        from u in _context.Users.Where(x => x.Id == ap.UserId).DefaultIfEmpty()
                                        select new {
                                            ap.Id,
                                            ap.UserId,
                                            ap.StageName,
                                            ap.Genres,
                                            ap.PricePerHour,
                                            ap.Location,
                                            ap.RatingAvg,
                                            ap.ExperienceYears,
                                            ap.SocialLinks,
                                            User = u != null ? new {
                                                u.Id,
                                                u.AvatarUrl
                                            } : null
                                        })
                                        .ToListAsync();

            // Debug API side
            foreach (var ap in artistProfiles)
            {
                Console.WriteLine($"API: Artist {ap.StageName} (id={ap.Id}, user_id={ap.UserId}): User.AvatarUrl='{ap.User?.AvatarUrl}'");
            }

            return artistProfiles;
        }

        // GET: api/ArtistProfiles/5
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<object>> GetArtistProfile(int id)
        {
            var artistProfile = await _context.ArtistProfiles
                .Include(ap => ap.User)
                .Select(ap => new {
                    ap.Id,
                    ap.UserId,
                    ap.StageName,
                    ap.Genres,
                    ap.PricePerHour,
                    ap.Location,
                    ap.RatingAvg,
                    ap.ExperienceYears,
                    ap.SocialLinks,
                    User = ap.User != null ? new {
                        ap.User.Id,
                        ap.User.AvatarUrl
                    } : null
                })
                .FirstOrDefaultAsync(ap => ap.Id == id);

            if (artistProfile == null)
            {
                return NotFound();
            }

            return artistProfile;
        }

        // PUT: api/ArtistProfiles/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutArtistProfile(int id, ArtistProfile artistProfile)
        {
            if (id != artistProfile.Id)
            {
                return BadRequest();
            }

            _context.Entry(artistProfile).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ArtistProfileExists(id))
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

        // POST: api/ArtistProfiles
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ArtistProfile>> PostArtistProfile(ArtistProfile artistProfile)
        {
            _context.ArtistProfiles.Add(artistProfile);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetArtistProfile", new { id = artistProfile.Id }, artistProfile);
        }

        // DELETE: api/ArtistProfiles/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArtistProfile(int id)
        {
            var artistProfile = await _context.ArtistProfiles.FindAsync(id);
            if (artistProfile == null)
            {
                return NotFound();
            }

            _context.ArtistProfiles.Remove(artistProfile);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ArtistProfileExists(int id)
        {
            return _context.ArtistProfiles.Any(e => e.Id == id);
        }
    }
}
