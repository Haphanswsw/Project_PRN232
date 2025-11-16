using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StageFlow.Models;
using System.Text.Json;

namespace StageFlow.Pages
{
    public class MyBookingsModel : PageModel
    {
        public User? CurrentUser { get; set; }

        public IActionResult OnGet()
        {
            // Check authentication - customers can view their own bookings
            var userJson = HttpContext.Session.GetString("user");
            if (string.IsNullOrEmpty(userJson))
            {
                return RedirectToPage("/Login");
            }

            CurrentUser = JsonSerializer.Deserialize<User>(userJson);

            // Could add role check here if needed, but customers should access this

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
