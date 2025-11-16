using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StageFlow.Models;
using System.Text.Json;

namespace StageFlow.Pages
{
    public class AdminDashboardModel : PageModel
    {
        public User? CurrentUser { get; set; }
        public List<UserViewModel> Users { get; set; } = new();
        public List<AdminBookingViewModel> Bookings { get; set; } = new();
        public List<LogViewModel> Logs { get; set; } = new();
        public string CurrentTab { get; set; } = "users";

        public class UserViewModel
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public string CreatedAt { get; set; } = string.Empty;
        }

        public class AdminBookingViewModel
        {
            public int Id { get; set; }
            public string Customer { get; set; } = string.Empty;
            public string Artist { get; set; } = string.Empty;
            public string EventTitle { get; set; } = string.Empty;
            public string Date { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public decimal Price { get; set; }
        }

        public class LogViewModel
        {
            public int Id { get; set; }
            public string Action { get; set; } = string.Empty;
            public string User { get; set; } = string.Empty;
            public string Timestamp { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
        }

        public IActionResult OnGet(string tab = "users")
        {
            // Check authentication and role
            var userJson = HttpContext.Session.GetString("user");
            if (string.IsNullOrEmpty(userJson))
            {
                return RedirectToPage("/Login");
            }

            CurrentUser = JsonSerializer.Deserialize<User>(userJson);
            if (CurrentUser?.Role != "admin")
            {
                return RedirectToPage("/Login");
            }

            CurrentTab = tab;
            LoadDashboardData();
            return Page();
        }

        public IActionResult OnPostLogout()
        {
            // Clear all session data
            HttpContext.Session.Clear();

            // Clear JWT cookie - must match exact cookie name used in login
            Response.Cookies.Append("auth_token", "", new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(-1), // Expire immediately
                HttpOnly = false,
                Secure = false, // Set to true in production (HTTPS)
                SameSite = SameSiteMode.Strict,
                Path = "/"
            });

            // Also try deleting via Delete method as backup
            Response.Cookies.Delete("auth_token");

            // Redirect to login
            return RedirectToPage("/Login");
        }

        private void LoadDashboardData()
        {
            // Mock users data
            Users = new List<UserViewModel>
            {
                new() { Id = 1, Name = "Nguyễn Văn A", Email = "nguyenvana@gmail.com", Role = "customer", Status = "active", CreatedAt = "2024-01-15" },
                new() { Id = 2, Name = "Nhạc sĩ Vàng", Email = "artist1@gmail.com", Role = "artist", Status = "active", CreatedAt = "2024-02-20" },
                new() { Id = 3, Name = "Trần Thị B", Email = "tranthib@gmail.com", Role = "customer", Status = "active", CreatedAt = "2024-03-10" },
                new() { Id = 4, Name = "DJ Thảo", Email = "djthao@gmail.com", Role = "artist", Status = "active", CreatedAt = "2024-03-25" },
                new() { Id = 5, Name = "Lê Văn C", Email = "levanc@gmail.com", Role = "customer", Status = "inactive", CreatedAt = "2024-04-05" },
            };

            // Mock bookings data for admin
            Bookings = new List<AdminBookingViewModel>
            {
                new() { Id = 1, Customer = "Nguyễn Văn A", Artist = "Nhạc sĩ Vàng", EventTitle = "Tiệc sinh nhật", Date = "2025-01-15", Status = "pending", Price = 1500000 },
                new() { Id = 2, Customer = "Trần Thị B", Artist = "DJ Thảo", EventTitle = "Đám cưới", Date = "2025-01-20", Status = "confirmed", Price = 3000000 },
                new() { Id = 3, Customer = "Lê Văn C", Artist = "Ca sĩ Minh", EventTitle = "Sự kiện công ty", Date = "2024-12-20", Status = "completed", Price = 2100000 },
            };

            // Mock logs data
            Logs = new List<LogViewModel>
            {
                new() { Id = 1, Action = "User Login", User = "Nguyễn Văn A", Timestamp = "2025-01-13 10:30:25", Status = "success" },
                new() { Id = 2, Action = "Booking Created", User = "Trần Thị B", Timestamp = "2025-01-13 11:15:00", Status = "success" },
                new() { Id = 3, Action = "Artist Registration", User = "DJ Thảo", Timestamp = "2025-01-13 14:20:10", Status = "success" },
                new() { Id = 4, Action = "Failed Login", User = "Unknown", Timestamp = "2025-01-13 15:45:30", Status = "failed" },
            };
        }
    }
}
