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
            return Page();
        }

        public IActionResult OnPostAcceptBooking(int bookingId)
        {
            // Mock acceptance - in real app, this would update database
            Console.WriteLine($"[StageFlow] Accepting booking: {bookingId}");

            // Refresh the page to show updated data
            return RedirectToPage();
        }

        public IActionResult OnPostRejectBooking(int bookingId)
        {
            // Mock rejection - in real app, this would update database
            Console.WriteLine($"[StageFlow] Rejecting booking: {bookingId}");

            // Refresh the page to show updated data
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
                CalculateStats();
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

        private void CalculateStats()
        {
            Stats = new DashboardStats
            {
                PendingCount = PendingBookings.Count,
                AvgRating = ArtistProfile?.RatingAvg ?? 0,
                MonthlyRevenue = UpcomingBookings.Sum(b => b.Price)
            };
        }
    }
}
