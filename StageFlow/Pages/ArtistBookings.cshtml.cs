using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StageFlow.Models;
using System.Text.Json;

namespace StageFlow.Pages
{
    public class ArtistBookingsModel : PageModel
    {
        public User? CurrentUser { get; set; }
        public List<BookingDetails> AllBookings { get; set; } = new();
        public List<BookingDetails> PendingBookings { get; set; } = new();
        public List<BookingDetails> ConfirmedBookings { get; set; } = new();
        public List<BookingDetails> CompletedBookings { get; set; } = new();
        public List<BookingDetails> CancelledBookings { get; set; } = new();
        public string ActiveTab { get; set; } = "pending";

        public class BookingDetails
        {
            public int Id { get; set; }
            public string EventTitle { get; set; } = string.Empty;
            public string CustomerName { get; set; } = string.Empty;
            public string StartTime { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public string Location { get; set; } = string.Empty;
        }

        public IActionResult OnGet(string tab = "pending")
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
            LoadBookings();
            return Page();
        }

        public IActionResult OnPostAcceptBooking(int bookingId)
        {
            // Handle accept logic
            return RedirectToPage();
        }

        public IActionResult OnPostRejectBooking(int bookingId)
        {
            // Handle reject logic
            return RedirectToPage();
        }

        public IActionResult OnPostCancelBooking(int bookingId)
        {
            // Handle cancel logic
            return RedirectToPage();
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

        private void LoadBookings()
        {
            AllBookings = new List<BookingDetails>
            {
                new() { Id = 1, EventTitle = "Tiệc sinh nhật", CustomerName = "Nguyễn Văn A", StartTime = "2025-01-15 19:00", Status = "pending", Price = 1500000, Location = "Hà Nội" },
                new() { Id = 2, EventTitle = "Đám cưới", CustomerName = "Trần Thị B", StartTime = "2025-01-20 18:00", Status = "confirmed", Price = 3000000, Location = "TP.HCM" },
                new() { Id = 3, EventTitle = "Sự kiện công ty", CustomerName = "Lê Văn C", StartTime = "2024-12-20 19:00", Status = "completed", Price = 2100000, Location = "Đà Nẵng" },
                new() { Id = 4, EventTitle = "Hội thảo", CustomerName = "Phạm Văn D", StartTime = "2024-12-15 14:00", Status = "cancelled", Price = 1800000, Location = "Hà Nội" },
            };

            PendingBookings = AllBookings.Where(b => b.Status == "pending").ToList();
            ConfirmedBookings = AllBookings.Where(b => b.Status == "confirmed").ToList();
            CompletedBookings = AllBookings.Where(b => b.Status == "completed").ToList();
            CancelledBookings = AllBookings.Where(b => b.Status == "cancelled").ToList();
        }

        public string GetStatusText(string status)
        {
            return status switch
            {
                "pending" => "Chờ duyệt",
                "confirmed" => "Đã xác nhận",
                "completed" => "Đã hoàn thành",
                "cancelled" => "Đã hủy",
                _ => status
            };
        }
    }
}
