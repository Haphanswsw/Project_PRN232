using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StageFlow.Models;
using System.Text.Json;

namespace StageFlow.Pages
{
    public class ArtistDashboardModel : PageModel
    {
        public User? CurrentUser { get; set; }
        public DashboardStats Stats { get; set; } = new();
        public List<BookingViewModel> PendingBookings { get; set; } = new();
        public List<BookingViewModel> UpcomingBookings { get; set; } = new();

        public class DashboardStats
        {
            public decimal MonthlyRevenue { get; set; } = 25000000;
            public int PendingCount { get; set; } = 5;
            public decimal AvgRating { get; set; } = 4.8M;
        }

        public class BookingViewModel
        {
            public int Id { get; set; }
            public string EventTitle { get; set; } = string.Empty;
            public string CustomerName { get; set; } = string.Empty;
            public string EventDate { get; set; } = string.Empty;
            public string StartTime { get; set; } = string.Empty;
            public decimal Price { get; set; }
        }

        public IActionResult OnGet()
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

            LoadDashboardData();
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
                HttpOnly = true,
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

        private void LoadDashboardData()
        {
            Stats = new DashboardStats();

            // Mock pending bookings
            PendingBookings = new List<BookingViewModel>
            {
                new() { Id = 1, EventTitle = "Tiệc sinh nhật", CustomerName = "Nguyễn Văn A", EventDate = "2025-01-15", StartTime = "19:00", Price = 1500000 },
                new() { Id = 2, EventTitle = "Sự kiện công ty", CustomerName = "Trần Thị B", EventDate = "2025-01-16", StartTime = "18:00", Price = 2000000 },
                new() { Id = 3, EventTitle = "Đám cưới", CustomerName = "Lê Văn C", EventDate = "2025-01-18", StartTime = "17:00", Price = 3000000 },
            };

            // Mock upcoming bookings
            UpcomingBookings = new List<BookingViewModel>
            {
                new() { Id = 4, EventTitle = "Đám cưới", CustomerName = "Phạm Văn D", EventDate = "2025-01-20", StartTime = "19:00", Price = 3000000 },
                new() { Id = 5, EventTitle = "Hội thảo", CustomerName = "Hoàng Thị E", EventDate = "2025-01-22", StartTime = "14:00", Price = 1800000 },
            };
        }
    }
}
