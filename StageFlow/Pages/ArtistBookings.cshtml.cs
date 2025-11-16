using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using StageFlow.Models;

namespace StageFlow.Pages
{
    public class ArtistBookingsModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public User? CurrentUser { get; set; }
        public List<BookingDetails> AllBookings { get; set; } = new();
        public List<BookingDetails> PendingBookings { get; set; } = new();
        public List<BookingDetails> ConfirmedBookings { get; set; } = new();
        public List<BookingDetails> UpcomingGigs { get; set; } = new();
        public List<BookingDetails> CompletedBookings { get; set; } = new();
        public List<BookingDetails> CancelledBookings { get; set; } = new();
        public string ActiveTab { get; set; } = "pending";

        public ArtistBookingsModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public class BookingDetails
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

        private class ArtistBookingApiModel
        {
            public int Id { get; set; }
            public string EventTitle { get; set; } = string.Empty;
            public string EventLocation { get; set; } = string.Empty;
            public DateTime StartTime { get; set; }
            public DateTime EndTime { get; set; }
            public string Status { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public string CustomerName { get; set; } = string.Empty;
        }

        public async Task<IActionResult> OnGet(string tab = "pending")
        {
            // Check authentication and role - Artists only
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

            ActiveTab = tab;
            await LoadArtistBookings();

            // Check for success/error messages from booking actions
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
            return RedirectToPage(new { tab = "confirmed" });
        }

        public async Task<IActionResult> OnPostRejectBooking(int bookingId)
        {
            await UpdateBookingStatus(bookingId, "Cancelled");
            return RedirectToPage(new { tab = "cancelled" });
        }

        public async Task<IActionResult> OnPostCancelBooking(int bookingId)
        {
            await UpdateBookingStatus(bookingId, "Cancelled");
            return RedirectToPage(new { tab = "cancelled" });
        }

        public IActionResult OnPostLogout()
        {
            // Clear all session data
            HttpContext.Session.Clear();

            // Clear JWT cookie - MATCH EXACT OPTIONS WITH LOGIN
            var expireOptions = new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(-1), // Expire immediately
                HttpOnly = true,
                Secure = false, // Set to true in production (HTTPS)
                SameSite = SameSiteMode.Strict,
                Path = "/"
            };

            Response.Cookies.Append("auth_token", "", expireOptions);
            Response.Cookies.Delete("auth_token");

            // Redirect to login
            return RedirectToPage("/Login");
        }

        private async Task LoadArtistBookings()
        {
            try
            {
                // Get JWT token from cookie for API authentication
                var token = Request.Cookies["auth_token"];
                if (string.IsNullOrEmpty(token))
                {
                    // No JWT token, bookings will be empty
                    AllBookings = new List<BookingDetails>();
                    return;
                }

                var apiUrl = "http://localhost:5293/api/Bookings/artist-bookings";

                // Clear existing headers and add authorization
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var apiBookings = JsonSerializer.Deserialize<List<ArtistBookingApiModel>>(jsonResponse,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (apiBookings != null)
                    {
                        AllBookings = apiBookings.Select(apiBooking => new BookingDetails
                        {
                            Id = apiBooking.Id,
                            EventTitle = apiBooking.EventTitle,
                            CustomerName = apiBooking.CustomerName ?? "Unknown Customer",
                            StartTime = apiBooking.StartTime,
                            EndTime = apiBooking.EndTime,
                            Status = apiBooking.Status,
                            Price = apiBooking.Price,
                            EventLocation = apiBooking.EventLocation
                        }).ToList();
                    }
                    else
                    {
                        AllBookings = new List<BookingDetails>();
                    }
                }
                else
                {
                    AllBookings = new List<BookingDetails>();
                }
            }
            catch (Exception)
            {
                AllBookings = new List<BookingDetails>();
            }

            // Categorize bookings
            PendingBookings = AllBookings.Where(b => b.Status == "Pending").ToList();
            ConfirmedBookings = AllBookings.Where(b => b.Status == "Confirmed").ToList();
            UpcomingGigs = AllBookings.Where(b => b.Status == "Confirmed" && b.StartTime > DateTime.UtcNow).ToList();
            CompletedBookings = AllBookings.Where(b => b.Status == "Completed").ToList();
            CancelledBookings = AllBookings.Where(b => b.Status == "Cancelled").ToList();
        }

        private async Task UpdateBookingStatus(int bookingId, string status)
        {
            try
            {
                // Get JWT token from cookie for API authentication
                var token = Request.Cookies["auth_token"];
                if (string.IsNullOrEmpty(token))
                {
                    TempData["ErrorMessage"] = "Bạn cần đăng nhập để thực hiện thao tác này!";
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
                    var statusText = GetStatusText(status);
                    TempData["SuccessMessage"] = $"Đã cập nhật trạng thái booking thành: {statusText}";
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
