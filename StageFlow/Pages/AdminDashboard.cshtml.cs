using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StageFlow.Models;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace StageFlow.Pages
{
    public class AdminDashboardModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public AdminDashboardModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public User? CurrentUser { get; set; }
        public List<UserViewModel> Users { get; set; } = new();
        public List<AdminBookingViewModel> Bookings { get; set; } = new();
        public List<LogViewModel> Logs { get; set; } = new();
        public string CurrentTab { get; set; } = "users";

        // Statistics calculated from real data
        public int TotalUsers { get; set; }
        public int TotalArtists { get; set; }
        public int MonthlyBookings { get; set; }
        public decimal MonthlyRevenue { get; set; }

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

        public async Task<IActionResult> OnGet(string tab = "users")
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
            await LoadDashboardData();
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

        private async Task LoadDashboardData()
        {
            try
            {
                // Get JWT token for API authentication
                var token = Request.Cookies["auth_token"];

                // Load real data from APIs
                await LoadUsersFromApi(token);
                await LoadBookingsFromApi(token);
                await LoadLogsFromApi(token);

                // Calculate statistics from real data
                CalculateStatistics();
            }
            catch (Exception ex)
            {
                // If API fails, use mock data as fallback
                Console.WriteLine($"Error loading admin dashboard data: {ex.Message}");
                LoadMockData();
            }
        }

        private async Task LoadUsersFromApi(string token)
        {
            var apiUrl = "http://localhost:5293/api/Users";
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync(apiUrl);

            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var apiUsers = JsonSerializer.Deserialize<List<ApiUserModel>>(jsonResponse,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiUsers != null)
                {
                    Users = apiUsers.Select(u => new UserViewModel
                    {
                        Id = u.Id,
                        Name = u.FullName ?? $"User {u.Id}",
                        Email = u.Email ?? "No email",
                        Role = string.IsNullOrEmpty(u.Role) ? "customer" : u.Role,
                        Status = "active", // Assume active unless we have a status field
                        CreatedAt = u.CreatedAt?.ToString("dd/MM/yyyy") ?? "Unknown"
                    }).ToList();
                }
            }
            else
            {
                // Fallback to mock data
                Users = new List<UserViewModel>
                {
                    new() { Id = 1, Name = "API Error: Could not load users", Email = "", Role = "", Status = "", CreatedAt = "" }
                };
            }
        }

        private async Task LoadBookingsFromApi(string token)
        {
            var apiUrl = "http://localhost:5293/api/Bookings";
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync(apiUrl);

            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var apiBookings = JsonSerializer.Deserialize<List<dynamic>>(jsonResponse,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiBookings != null)
                {
                    Bookings = apiBookings.Select(b =>
                    {
                        JsonElement jElement = (JsonElement)b;
                        var obj = JsonSerializer.Deserialize<Dictionary<string, object>>(jElement.ToString());

                        // Fix Vietnamese text encoding issue
                        var eventTitle = obj["eventTitle"]?.ToString() ?? "";
                        var decodedTitle = System.Web.HttpUtility.HtmlDecode(eventTitle);

                        return new AdminBookingViewModel
                        {
                            Id = int.Parse(obj["id"].ToString()),
                            Customer = "Customer ID: " + obj["customerId"].ToString(), // We'll need to enhance this
                            Artist = "Artist ID: " + obj["artistId"].ToString(), // We'll need to enhance this
                            EventTitle = decodedTitle,
                            Date = obj.ContainsKey("startTime") ? DateTime.Parse(obj["startTime"].ToString()).ToString("dd/MM/yyyy") : "Unknown",
                            Status = obj["status"]?.ToString() ?? "Unknown",
                            Price = decimal.Parse(obj["price"].ToString())
                        };
                    }).ToList();
                }
            }
            else
            {
                // Fallback to mock data
                Bookings = new List<AdminBookingViewModel>
                {
                    new() { Id = 1, Customer = "API Error: Could not load bookings", Artist = "", EventTitle = "", Date = "", Status = "", Price = 0 }
                };
            }
        }

        private async Task LoadLogsFromApi(string token)
        {
            var apiUrl = "http://localhost:5293/api/AuditLogs";
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync(apiUrl);

            if (response.IsSuccessStatusCode)
            {
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var apiLogs = JsonSerializer.Deserialize<List<ApiLogModel>>(jsonResponse,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (apiLogs != null)
                {
                    Logs = apiLogs.Select(l => new LogViewModel
                    {
                        Id = l.Id,
                        Action = l.Action ?? "Unknown Action",
                        User = l.User ?? "System",
                        Timestamp = l.Timestamp?.ToString("dd/MM/yyyy HH:mm:ss") ?? "Unknown",
                        Status = l.Status ?? "unknown"
                    }).ToList();
                }
            }
            else
            {
                // Fallback to mock data
                Logs = new List<LogViewModel>
                {
                    new() { Id = 1, Action = "API Error: Could not load logs", User = "", Timestamp = "", Status = "" }
                };
            }
        }

        private void CalculateStatistics()
        {
            // Calculate statistics from loaded data
            TotalUsers = Users.Count;
            TotalArtists = Users.Count(u => u.Role == "artist");

            // Calculate monthly bookings and revenue (current month)
            var currentMonth = DateTime.Now.Month;
            var currentYear = DateTime.Now.Year;

            var monthlyBookings = Bookings.Where(b =>
                b.Date != "Unknown" &&
                b.Status != "Cancelled" &&
                DateTime.TryParse(b.Date, out var date) &&
                date.Month == currentMonth &&
                date.Year == currentYear);

            MonthlyBookings = monthlyBookings.Count();
            MonthlyRevenue = monthlyBookings.Sum(b => b.Price);

            // Format numbers for display
            TotalUsers = Users.Count(u => !string.IsNullOrEmpty(u.Name) && !u.Name.Contains("API Error"));
            TotalArtists = Users.Count(u => u.Role == "artist" && !string.IsNullOrEmpty(u.Name) && !u.Name.Contains("API Error"));
        }

        private void LoadMockData()
        {
            // Mock users data
            Users = new List<UserViewModel>
            {
                new() { Id = 1, Name = "Nguyễn Văn A", Email = "nguyenvana@gmail.com", Role = "customer", Status = "active", CreatedAt = "15/01/2024" },
                new() { Id = 2, Name = "Nhạc sĩ Vàng", Email = "artist1@gmail.com", Role = "artist", Status = "active", CreatedAt = "20/02/2024" },
                new() { Id = 3, Name = "Trần Thị B", Email = "tranthib@gmail.com", Role = "customer", Status = "active", CreatedAt = "10/03/2024" },
                new() { Id = 4, Name = "DJ Thảo", Email = "djthao@gmail.com", Role = "artist", Status = "active", CreatedAt = "25/03/2024" },
                new() { Id = 5, Name = "Lê Văn C", Email = "levanc@gmail.com", Role = "customer", Status = "inactive", CreatedAt = "05/04/2024" },
            };

            // Mock bookings data for admin
            Bookings = new List<AdminBookingViewModel>
            {
                new() { Id = 1, Customer = "Nguyễn Văn A", Artist = "Nhạc sĩ Vàng", EventTitle = "Tiệc sinh nhật", Date = "15/01/2025", Status = "pending", Price = 1500000 },
                new() { Id = 2, Customer = "Trần Thị B", Artist = "DJ Thảo", EventTitle = "Đám cưới", Date = "20/01/2025", Status = "confirmed", Price = 3000000 },
                new() { Id = 3, Customer = "Lê Văn C", Artist = "Ca sĩ Minh", EventTitle = "Sự kiện công ty", Date = "20/12/2024", Status = "completed", Price = 2100000 },
            };

            // Mock logs data
            Logs = new List<LogViewModel>
            {
                new() { Id = 1, Action = "User Login", User = "Nguyễn Văn A", Timestamp = "13/01/2025 10:30:25", Status = "success" },
                new() { Id = 2, Action = "Booking Created", User = "Trần Thị B", Timestamp = "13/01/2025 11:15:00", Status = "success" },
                new() { Id = 3, Action = "Artist Registration", User = "DJ Thảo", Timestamp = "13/01/2025 14:20:10", Status = "success" },
                new() { Id = 4, Action = "Failed Login", User = "Unknown", Timestamp = "13/01/2025 15:45:30", Status = "failed" },
            };
        }

        // API Model classes for deserialization
        private class ApiUserModel
        {
            public int Id { get; set; }
            public string FullName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
            public DateTime? CreatedAt { get; set; }
        }

        private class ApiLogModel
        {
            public int Id { get; set; }
            public string Action { get; set; } = string.Empty;
            public string User { get; set; } = string.Empty;
            public DateTime? Timestamp { get; set; }
            public string Status { get; set; } = string.Empty;
        }
    }
}
