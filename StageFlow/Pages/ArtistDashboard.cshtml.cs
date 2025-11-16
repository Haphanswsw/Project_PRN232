using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using StageFlow.Models;

namespace StageFlow.Pages
{
    public class ArtistDashboardModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public User? CurrentUser { get; set; }
        public DashboardStats Stats { get; set; } = new();
        public List<BookingViewModel> PendingBookings { get; set; } = new();
        public List<BookingViewModel> UpcomingBookings { get; set; } = new();
        public ArtistProfileData? ArtistProfile { get; set; }

        public ArtistDashboardModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public class DashboardStats
        {
            public decimal MonthlyRevenue { get; set; }
            public int PendingCount { get; set; }
            public decimal AvgRating { get; set; }
        }

        public class BookingViewModel
        {
            public int Id { get; set; }
            public string EventTitle { get; set; } = string.Empty;
            public string CustomerName { get; set; } = string.Empty;
            public DateTime StartTime { get; set; }
            public DateTime EndTime { get; set; }
            public string Status { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public string EventLocation { get; set; } = string.Empty;
        }

        public class ArtistProfileData
        {
            public int Id { get; set; }
            public int UserId { get; set; }
            public string StageName { get; set; } = string.Empty;
            public string Genres { get; set; } = string.Empty;
            public decimal PricePerHour { get; set; }
            public string Location { get; set; } = string.Empty;
            public decimal? RatingAvg { get; set; }
            public byte? ExperienceYears { get; set; }
            public string? SocialLinks { get; set; }
            public UserData? User { get; set; }

            public class UserData
            {
                public string FullName { get; set; } = string.Empty;
                public string Email { get; set; } = string.Empty;
                public string Phone { get; set; } = string.Empty;
                public string? AvatarUrl { get; set; }
                public string? Bio { get; set; }
            }
        }

        public async Task<IActionResult> OnGet()
        {
            // Check authentication and role
            var userJson = HttpContext.Session.GetString("user");
            if (string.IsNullOrEmpty(userJson))
            {
                return RedirectToPage("/Login");
            }

            CurrentUser = JsonSerializer.Deserialize<User>(userJson);
            if (CurrentUser?.Role != "artist")
            {
                return RedirectToPage("/Login");
            }

            await LoadDashboardDataAsync();

            // Check for success/error messages
            var successMessage = TempData["SuccessMessage"] as string;
            if (!string.IsNullOrEmpty(successMessage))
            {
                ViewData["SuccessMessage"] = successMessage;
            }

            var errorMessage = TempData["ErrorMessage"] as string;
            if (!string.IsNullOrEmpty(errorMessage))
            {
                ViewData["ErrorMessage"] = errorMessage;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAcceptBooking(int bookingId)
        {
            await UpdateBookingStatus(bookingId, "Confirmed");
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRejectBooking(int bookingId, string? rejectionReason = null)
        {
            await UpdateBookingStatus(bookingId, "Cancelled");
            return RedirectToPage();
        }

        public IActionResult OnPostLogout()
        {
            // LOG: Check current session state
            var userJson = HttpContext.Session.GetString("user");
            Console.WriteLine($"[LOGOUT] Current session user: {userJson}");

            // Clear all session data
            HttpContext.Session.Clear();
            Console.WriteLine("[LOGOUT] Session cleared");

            // Clear JWT cookie - MATCH EXACT OPTIONS WITH LOGIN
            var expireOptions = new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(-1), // Expire immediately
                HttpOnly = false,
                Secure = false, // Set to true in production (HTTPS)
                SameSite = SameSiteMode.Strict,
                Path = "/"
            };

            Response.Cookies.Append("auth_token", "", expireOptions);
            Console.WriteLine("[LOGOUT] Cookie expired via Append");

            // Also try deleting via Delete method as backup
            Response.Cookies.Delete("auth_token");

            // VERIFICATION: Try to get cookie after deletion
            var cookieValue = Request.Cookies["auth_token"];
            Console.WriteLine($"[LOGOUT] Cookie value after deletion: {cookieValue}");

            // Redirect to login
            Console.WriteLine("[LOGOUT] Redirecting to login");
            return RedirectToPage("/Login");
        }

        private async Task LoadDashboardDataAsync()
        {
            try
            {
                // Get JWT token from cookie for API authentication
                var token = Request.Cookies["auth_token"];
                if (string.IsNullOrEmpty(token))
                {
                    // If no token, use empty data
                    Stats = new DashboardStats();
                    PendingBookings = new List<BookingViewModel>();
                    UpcomingBookings = new List<BookingViewModel>();
                    return;
                }

                // Load artist profile
                await LoadArtistProfileAsync();

                // Load bookings
                await LoadArtistBookingsAsync();

                // Calculate stats
                await CalculateStats();
            }
            catch (Exception)
            {
                // If error, use empty data
                Stats = new DashboardStats();
                PendingBookings = new List<BookingViewModel>();
                UpcomingBookings = new List<BookingViewModel>();
            }
        }

        private async Task LoadArtistProfileAsync()
        {
            var apiUrl = "http://localhost:5293/api/ArtistProfiles/my-profile";

            // Clear existing headers and add authorization
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Request.Cookies["auth_token"]);

            var response = await _httpClient.GetAsync(apiUrl);

            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                ArtistProfile = JsonSerializer.Deserialize<ArtistProfileData>(jsonResponse,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
        }

        private async Task LoadArtistBookingsAsync()
        {
            var apiUrl = "http://localhost:5293/api/Bookings/artist-bookings";

            var response = await _httpClient.GetAsync(apiUrl);

            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var apiBookings = JsonSerializer.Deserialize<List<dynamic>>(jsonResponse,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiBookings != null)
                {
                    var allBookings = apiBookings.Select(b =>
                    {
                        // Parse JSON properties properly
                        JsonElement jElement = (JsonElement)b;
                        var obj = JsonSerializer.Deserialize<Dictionary<string, object>>(jElement.ToString());

                        return new BookingViewModel
                        {
                            Id = int.Parse(obj["id"].ToString()),
                            EventTitle = obj["eventTitle"]?.ToString() ?? "",
                            CustomerName = obj["customerName"]?.ToString() ?? "Unknown Customer",
                            StartTime = DateTime.Parse(obj["startTime"].ToString()),
                            EndTime = DateTime.Parse(obj["endTime"].ToString()),
                            Status = obj["status"]?.ToString() ?? "",
                            Price = decimal.Parse(obj["price"].ToString()),
                            EventLocation = obj["eventLocation"]?.ToString() ?? ""
                        };
                    }).ToList();

                    PendingBookings = allBookings.Where(b => b.Status == "Pending").Take(5).ToList();
                    UpcomingBookings = allBookings.Where(b => b.Status == "Confirmed" &&
                        b.StartTime > DateTime.Now).OrderBy(b => b.StartTime).Take(5).ToList();
                }
            }
        }

        private async Task CalculateStats()
        {
            // Calculate monthly revenue from completed bookings this month
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            // Load all bookings for revenue calculation
            var allBookings = await LoadAllArtistBookingsAsync();
            var earningsThisMonth = allBookings.Where(b =>
                (b.Status == "Completed" || b.Status == "Confirmed") &&
                b.StartTime.Month == currentMonth &&
                b.StartTime.Year == currentYear);

            Stats = new DashboardStats
            {
                PendingCount = PendingBookings.Count,
                MonthlyRevenue = earningsThisMonth.Sum(b => b.Price)
            };

            // Calculate average rating from reviews
            await CalculateAverageRating();
        }

        private async Task<List<BookingViewModel>> LoadAllArtistBookingsAsync()
        {
            var apiUrl = "http://localhost:5293/api/Bookings/artist-bookings";

            var response = await _httpClient.GetAsync(apiUrl);

            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var apiBookings = JsonSerializer.Deserialize<List<dynamic>>(jsonResponse,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiBookings != null)
                {
                    return apiBookings.Select(b =>
                    {
                        JsonElement jElement = (JsonElement)b;
                        var obj = JsonSerializer.Deserialize<Dictionary<string, object>>(jElement.ToString());

                        return new BookingViewModel
                        {
                            Id = int.Parse(obj["id"].ToString()),
                            EventTitle = obj["eventTitle"]?.ToString() ?? "",
                            CustomerName = obj["customerName"]?.ToString() ?? "Unknown Customer",
                            StartTime = DateTime.Parse(obj["startTime"].ToString()),
                            EndTime = DateTime.Parse(obj["endTime"].ToString()),
                            Status = obj["status"]?.ToString() ?? "",
                            Price = decimal.Parse(obj["price"].ToString()),
                            EventLocation = obj["eventLocation"]?.ToString() ?? ""
                        };
                    }).ToList();
                }
            }

            return new List<BookingViewModel>();
        }

        private async Task CalculateAverageRating()
        {
            try
            {
                Console.WriteLine($"[ARTIST_DASHBOARD] Calculating rating for artist profile ID: {ArtistProfile?.Id}, UserId: {ArtistProfile?.UserId}");

                // Get JWT token from cookie for API authentication
                var token = Request.Cookies["auth_token"];
                if (string.IsNullOrEmpty(token))
                {
                    Stats.AvgRating = 0;
                    return;
                }

                var artistUserId = ArtistProfile?.UserId ?? 0;
                var apiUrl = $"http://localhost:5293/api/Reviews/artist/{artistUserId}";
                Console.WriteLine($"[ARTIST_DASHBOARD] Calling API: {apiUrl}");

                // Clear existing headers and add authorization
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync(apiUrl);
                Console.WriteLine($"[ARTIST_DASHBOARD] API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[ARTIST_DASHBOARD] API Response: {jsonResponse}");
                    var reviews = JsonSerializer.Deserialize<List<dynamic>>(jsonResponse,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (reviews != null && reviews.Count > 0)
                    {
                        Console.WriteLine($"[ARTIST_DASHBOARD] Found {reviews.Count} reviews");
                        var totalRating = reviews.Sum(r =>
                        {
                            JsonElement jElement = (JsonElement)r;
                            var obj = JsonSerializer.Deserialize<Dictionary<string, object>>(jElement.ToString());
                            var rating = decimal.Parse(obj["rating"].ToString());
                            Console.WriteLine($"[ARTIST_DASHBOARD] Review rating: {rating}");
                            return rating;
                        });

                        Stats.AvgRating = Math.Round(totalRating / reviews.Count, 2);
                        Console.WriteLine($"[ARTIST_DASHBOARD] Calculated average rating: {Stats.AvgRating}");
                    }
                    else
                    {
                        Console.WriteLine($"[ARTIST_DASHBOARD] No reviews found");
                        Stats.AvgRating = 0;
                    }
                }
                else
                {
                    Console.WriteLine($"[ARTIST_DASHBOARD] API call failed: {response.StatusCode}");
                    Stats.AvgRating = 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ARTIST_DASHBOARD] Error calculating rating: {ex.Message}");
                Stats.AvgRating = 0;
            }
        }

        private async Task UpdateBookingStatus(int bookingId, string status)
        {
            try
            {
                // Get JWT token from cookie for API authentication
                var token = Request.Cookies["auth_token"];
                if (string.IsNullOrEmpty(token))
                {
                    return;
                }

                var apiUrl = $"http://localhost:5293/api/Bookings/{bookingId}/status";

                // Clear existing headers and add authorization
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var requestData = new { Status = status };
                var response = await _httpClient.PutAsJsonAsync(apiUrl, requestData);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = $"Đã cập nhật trạng thái booking thành: {GetStatusText(status)}";
                }
                else
                {
                    var errorResponse = await response.Content.ReadAsStringAsync();
                    TempData["ErrorMessage"] = $"Không thể cập nhật trạng thái booking: {errorResponse}";
                    Console.WriteLine($"Failed to update booking status: {response.StatusCode} - {errorResponse}");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi kết nối server: {ex.Message}";
                Console.WriteLine($"Error updating booking status: {ex.Message}");
            }
        }

        public string GetStatusText(string status)
        {
            return status switch
            {
                "Pending" => "Chờ duyệt",
                "Confirmed" => "Đã xác nhận",
                "Completed" => "Đã hoàn thành",
                "Cancelled" => "Đã hủy",
                _ => status
            };
        }
    }
}
