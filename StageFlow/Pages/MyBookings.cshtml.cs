using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using StageFlow.Models;

namespace StageFlow.Pages
{
    public class MyBookingsModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public User? CurrentUser { get; set; }
        public List<BookingViewModel> UserBookings { get; set; } = new();

        public MyBookingsModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public class BookingViewModel
        {
            public int Id { get; set; }
            public int ArtistId { get; set; }
            public string ArtistName { get; set; } = string.Empty;
            public string StageName { get; set; } = string.Empty;
            public string EventTitle { get; set; } = string.Empty;
            public string EventLocation { get; set; } = string.Empty;
            public DateTime StartTime { get; set; }
            public DateTime EndTime { get; set; }
            public string Status { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        public async Task<IActionResult> OnGet()
        {
            // Check authentication using session (consistent with other pages)
            var userJson = HttpContext.Session.GetString("user");
            if (string.IsNullOrEmpty(userJson))
            {
                return RedirectToPage("/Login");
            }

            CurrentUser = JsonSerializer.Deserialize<User>(userJson);

            // Load bookings for this user
            await LoadUserBookings();

            // Check for success/error messages from booking creation
            var successMessage = TempData["SuccessMessage"] as string;
            if (!string.IsNullOrEmpty(successMessage))
            {
                ViewData["SuccessMessage"] = successMessage;
            }

            return Page();
        }

        private async Task LoadUserBookings()
        {
            try
            {
                // Get JWT token from cookie for API authentication
                var token = Request.Cookies["auth_token"];
                if (string.IsNullOrEmpty(token))
                {
                    // No JWT token, bookings will be empty
                    UserBookings = new List<BookingViewModel>();
                    return;
                }

                var apiUrl = "http://localhost:5293/api/Bookings/my-bookings";

                // Clear existing headers and add authorization
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var bookingData = JsonSerializer.Deserialize<List<dynamic>>(jsonResponse,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (bookingData != null)
                    {
                        UserBookings = bookingData.Select(b =>
                        {
                            // Get value from dynamic object
                            string artistName = b.GetProperty("artistName")?.GetString() ?? "Unknown Artist";

                            return new BookingViewModel
                            {
                                Id = b.GetProperty("id").GetInt32(),
                                ArtistId = b.GetProperty("artistId").GetInt32(),
                                EventTitle = b.GetProperty("eventTitle").GetString() ?? "",
                                EventLocation = b.GetProperty("eventLocation").GetString() ?? "",
                                StartTime = b.GetProperty("startTime").GetDateTime(),
                                EndTime = b.GetProperty("endTime").GetDateTime(),
                                Status = b.GetProperty("status").GetString() ?? "",
                                Price = b.GetProperty("price").GetDecimal(),
                                CreatedAt = b.GetProperty("createdAt").GetDateTime(),
                                ArtistName = artistName,
                                // For now assume artist name is the stage name too
                                StageName = artistName
                            };
                        }).ToList();
                    }
                }
                else
                {
                    UserBookings = new List<BookingViewModel>();
                }
            }
            catch (Exception)
            {
                UserBookings = new List<BookingViewModel>();
            }
        }

        public IActionResult OnPostLogout()
        {
            // Clear all session data
            HttpContext.Session.Clear();

            // Clear JWT cookie - must match exact cookie name used in login
            Response.Cookies.Append("auth_token", "", new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(-1), // Expire immediately
                HttpOnly = true,
                Secure = false, // Set to true in production (HTTPS)
                SameSite = SameSiteMode.Strict,
                Path = "/"
            });

            // Also try deleting via Delete method as backup
            Response.Cookies.Delete("auth_token");

            // Redirect to login
            return RedirectToPage("/Login");
        }
    }
}
