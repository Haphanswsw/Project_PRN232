using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace StageFlow.Pages
{
    public class ArtistDetailModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public ArtistDetailViewModel Artist { get; set; } = new();
        public List<AvailabilitySlotViewModel> AvailabilitySlots { get; set; } = new();
        public List<ReviewViewModel> Reviews { get; set; } = new();

        public ArtistDetailModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public class ArtistDetailViewModel
        {
            public int Id { get; set; }
            public int UserId { get; set; }
            public string StageName { get; set; } = string.Empty;
            public string Genres { get; set; } = string.Empty;
            public decimal PricePerHour { get; set; }
            public decimal? RatingAvg { get; set; }
            public string Bio { get; set; } = string.Empty;
            public byte? ExperienceYears { get; set; }
            public string Location { get; set; } = string.Empty;
            public string AvatarUrl { get; set; } = string.Empty;
        }

        public class AvailabilitySlotViewModel
        {
            public int Id { get; set; }
            public string Date { get; set; } = string.Empty;
            public string StartTime { get; set; } = string.Empty;
            public string EndTime { get; set; } = string.Empty;
            public bool IsBooked { get; set; }
        }

        public class ReviewViewModel
        {
            public int Id { get; set; }
            public decimal Rating { get; set; }
            public string Comment { get; set; } = string.Empty;
            public string CustomerName { get; set; } = string.Empty;
            public DateTime CreatedAt { get; set; }
        }

        public async Task<IActionResult> OnGet(int id)
        {
            await LoadArtistDetail(id);
            await LoadAvailabilitySlots(id);
            await LoadReviews(id);

            // Calculate live rating from reviews (not from cached profile data)
            await CalculateLiveRating(id);

            return Page();
        }

        private async Task LoadArtistDetail(int artistId)
        {
            try
            {
                // Copy exact same logic from Discovery
                var apiUrl = "http://localhost:5293/api/ArtistProfiles";
                var response = await _httpClient.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();

                    // Deserialize the API response to ArtistProfile objects
                    var artistProfiles = JsonSerializer.Deserialize<List<ArtistProfileViewModel>>(jsonResponse,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    // Find the specific artist by ID
                    var artistDetail = artistProfiles?.FirstOrDefault(a => a.Id == artistId);

                    if (artistDetail != null)
                    {
                        // Debug same as Discovery
                        var userId = artistDetail.User?.Id;
                        var userAvatar = artistDetail.User?.AvatarUrl;
                        Console.WriteLine($"ArtistDetail: Artist {artistDetail.StageName} (user_id={artistDetail.UserId}): User.Id={userId}, User.AvatarUrl='{userAvatar}'");

                        // Use same mapping logic as Discovery
                        Artist = new ArtistDetailViewModel
                        {
                            Id = artistDetail.Id,
                            UserId = artistDetail.UserId,
                            StageName = artistDetail.StageName ?? "Unknown Artist",
                            Genres = artistDetail.Genres ?? "Various",
                            PricePerHour = artistDetail.PricePerHour,
                            RatingAvg = artistDetail.RatingAvg,
                            AvatarUrl = userAvatar ?? "https://img.freepik.com/premium-vector/vector-illustration-singer-avatar_558677-930.jpg",
                            Bio = "Bio will be added later", // TODO: Add bio to ArtistProfile model
                            ExperienceYears = artistDetail.ExperienceYears,
                            Location = artistDetail.Location ?? "Unknown"
                        };
                    }
                    else
                    {
                        // Artist not found
                        Artist = new ArtistDetailViewModel
                        {
                            Id = artistId,
                            StageName = "Artist Not Found",
                            Genres = "N/A",
                            AvatarUrl = "https://img.freepik.com/premium-vector/vector-illustration-singer-avatar_558677-930.jpg"
                        };
                    }
                }
                else
                {
                    // Fallback
                    Artist = new ArtistDetailViewModel
                    {
                        Id = artistId,
                        StageName = "Artist Not Found",
                        Genres = "N/A",
                        AvatarUrl = "https://img.freepik.com/premium-vector/vector-illustration-singer-avatar_558677-930.jpg"
                    };
                }
            }
            catch (Exception)
            {
                // Fallback
                Artist = new ArtistDetailViewModel
                {
                    Id = artistId,
                    StageName = "Error Loading Artist",
                    Genres = "N/A",
                    AvatarUrl = "https://img.freepik.com/premium-vector/vector-illustration-singer-avatar_558677-930.jpg"
                };
            }
        }

        private async Task LoadAvailabilitySlots(int artistId)
        {
            try
            {
                var apiUrl = $"http://localhost:5293/api/ArtistAvailabilities/artist/{artistId}";
                var response = await _httpClient.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[ArtistDetail] API Response for artist {artistId}: {jsonResponse}");

                    var slots = JsonSerializer.Deserialize<List<AvailabilitySlotApiModel>>(jsonResponse,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    Console.WriteLine($"[ArtistDetail] Deserialized {slots?.Count ?? 0} slots");

                    if (slots != null && slots.Count > 0)
                    {
                        AvailabilitySlots = slots.Select(s => {
                            var dateStr = s.StartTime?.ToString("yyyy-MM-dd") ?? "";
                            var startStr = s.StartTime?.ToString("HH:mm") ?? "";
                            var endStr = s.EndTime?.ToString("HH:mm") ?? "";

                            Console.WriteLine($"[ArtistDetail] Slot {s.Id}: Date={dateStr}, Start={startStr}, End={endStr}, IsBooked={s.IsBooked}");

                            return new AvailabilitySlotViewModel
                            {
                                Id = s.Id,
                                Date = dateStr,
                                StartTime = startStr,
                                EndTime = endStr,
                                IsBooked = s.IsBooked
                            };
                        }).ToList();

                        Console.WriteLine($"[ArtistDetail] Final AvailabilitySlots count: {AvailabilitySlots.Count}");
                    }
                    else
                    {
                        Console.WriteLine($"[ArtistDetail] No slots found for artist {artistId}");
                        AvailabilitySlots = new List<AvailabilitySlotViewModel>();
                    }
                }
                else
                {
                    Console.WriteLine($"[ArtistDetail] API call failed for artist {artistId}: {response.StatusCode}");
                    AvailabilitySlots = new List<AvailabilitySlotViewModel>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ArtistDetail] Exception for artist {artistId}: {ex.Message}");
                AvailabilitySlots = new List<AvailabilitySlotViewModel>();
            }
        }

        private async Task LoadReviews(int artistProfileId)
        {
            try
            {
                // Use UserId for reviews, not ProfileId
                var userId = Artist?.UserId ?? artistProfileId;
                var apiUrl = $"http://localhost:5293/api/Reviews/artist/{userId}";
                var response = await _httpClient.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var reviews = JsonSerializer.Deserialize<List<ReviewApiModel>>(jsonResponse,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (reviews != null)
                    {
                        Reviews = reviews.Select(r => new ReviewViewModel
                        {
                            Id = r.Id,
                            Rating = r.Rating,
                            Comment = r.Comment ?? "",
                            CustomerName = r.Customer?.FullName ?? "Anonymous",
                            CreatedAt = r.CreatedAt
                        }).ToList();
                    }
                }
                else
                {
                    Reviews = new List<ReviewViewModel>();
                }
            }
            catch (Exception)
            {
                Reviews = new List<ReviewViewModel>();
            }
        }

        private async Task CalculateLiveRating(int artistProfileId)
        {
            try
            {
                Console.WriteLine($"[ARTIST_DETAIL] Calculating live rating for artist profile ID: {artistProfileId}");

                // If we already loaded reviews, use them directly
                if (Reviews.Any())
                {
                    var totalRating = Reviews.Sum(r => r.Rating);
                    Artist.RatingAvg = Math.Round(totalRating / Reviews.Count, 2);
                    Console.WriteLine($"[ARTIST_DETAIL] Calculated rating from loaded reviews: {Artist.RatingAvg}");
                }
                else
                {
                    // Otherwise, fetch reviews specifically for rating calculation
                    var userId = Artist?.UserId ?? artistProfileId;
                    var apiUrl = $"http://localhost:5293/api/Reviews/artist/{userId}";
                    var response = await _httpClient.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        var jsonResponse = await response.Content.ReadAsStringAsync();
                        var reviews = JsonSerializer.Deserialize<List<dynamic>>(jsonResponse,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        if (reviews != null && reviews.Count > 0)
                        {
                            var totalRating = reviews.Sum(r =>
                            {
                                JsonElement jElement = (JsonElement)r;
                                var obj = JsonSerializer.Deserialize<Dictionary<string, object>>(jElement.ToString());
                                return decimal.Parse(obj["rating"].ToString());
                            });

                            Artist.RatingAvg = Math.Round(totalRating / reviews.Count, 2);
                            Console.WriteLine($"[ARTIST_DETAIL] Calculated rating from API: {Artist.RatingAvg}");
                        }
                        else
                        {
                            Artist.RatingAvg = 0;
                            Console.WriteLine($"[ARTIST_DETAIL] No reviews found for artist {userId}");
                        }
                    }
                    else
                    {
                        Artist.RatingAvg = 0;
                        Console.WriteLine($"[ARTIST_DETAIL] API call failed: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ARTIST_DETAIL] Error calculating live rating: {ex.Message}");
                Artist.RatingAvg = 0;
            }
        }

        private class ArtistProfileViewModel
        {
            public int Id { get; set; }
            public int UserId { get; set; }
            public string StageName { get; set; } = string.Empty;
            public string Genres { get; set; } = string.Empty;
            public decimal PricePerHour { get; set; }
            public decimal? RatingAvg { get; set; }
            public byte? ExperienceYears { get; set; }
            public string Location { get; set; } = string.Empty;
            public UserViewModel User { get; set; }
        }

        private class UserViewModel
        {
            public int Id { get; set; }
            public string AvatarUrl { get; set; } = string.Empty;
        }

        private class AvailabilitySlotApiModel
        {
            public int Id { get; set; }
            public DateTime? StartTime { get; set; }
            public DateTime? EndTime { get; set; }
            public bool IsBooked { get; set; }
        }

        private class ReviewApiModel
        {
            public int Id { get; set; }
            public decimal Rating { get; set; }
            public string Comment { get; set; } = string.Empty;
            public DateTime CreatedAt { get; set; }
            public CustomerViewModel Customer { get; set; }
        }

        private class CustomerViewModel
        {
            public string FullName { get; set; } = string.Empty;
        }

        public async Task<IActionResult> OnPostCreateBooking(
            string eventTitle,
            string eventLocation,
            int availabilitySlotId)
        {
            // Extract artist ID from route parameters since Artist.Id might not be loaded in POST
            var artistIdStr = RouteData.Values["id"]?.ToString() ?? "0";
            if (!int.TryParse(artistIdStr, out int artistId))
            {
                artistId = 0; // fallback
            }

            try
            {
                // Get JWT token from cookie
                var token = Request.Cookies["auth_token"];
                if (string.IsNullOrEmpty(token))
                {
                    TempData["ErrorMessage"] = "Bạn cần đăng nhập để đặt lịch!";
                    return RedirectToPage("/Login");
                }

                var bookingRequest = new
                {
                    availabilitySlotId = availabilitySlotId,
                    eventTitle = eventTitle,
                    eventLocation = eventLocation
                };

                var apiUrl = "http://localhost:5293/api/Bookings";

                // Clear existing headers to avoid conflicts
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var postResponse = await _httpClient.PostAsJsonAsync(apiUrl, bookingRequest);

                if (postResponse.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Yêu cầu đặt lịch đã được gửi thành công!";
                    return RedirectToPage("/MyBookings");
                }
                else if (postResponse.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    TempData["ErrorMessage"] = "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại!";
                    return RedirectToPage("/Login");
                }
                else if (postResponse.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    TempData["ErrorMessage"] = "Lịch hẹn này vừa được đặt. Vui lòng chọn lịch khác!";
                    return RedirectToPage(new { id = artistId });
                }
                else
                {
                    var error = await postResponse.Content.ReadAsStringAsync();
                    TempData["ErrorMessage"] = $"Có lỗi xảy ra: {error}";
                    return RedirectToPage(new { id = artistId });
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Lỗi kết nối server. Vui lòng thử lại sau!";
                return RedirectToPage(new { id = artistId });
            }
        }

        public IActionResult OnPostLogout()
        {
            // Clear all session data
            HttpContext.Session.Clear();

            // Clear JWT cookie
            Response.Cookies.Append("auth_token", "", new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(-1),
                HttpOnly = true,
                Path = "/"
            });
            Response.Cookies.Delete("auth_token");

            return RedirectToPage("/Login");
        }
    }
}
