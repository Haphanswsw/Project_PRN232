using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StageFlow.Models;
using System.Text.Json;

namespace StageFlow.Pages
{
    public class AvailabilityModel : PageModel
    {
        public User? CurrentUser { get; set; }

        public IActionResult OnGet()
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

            return Page();
        }

        public IActionResult OnPostLogout()
        {
            // Clear all session data
            HttpContext.Session.Clear();

            // Clear JWT cookie - match exact options with login
            Response.Cookies.Append("auth_token", "", new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(-1),
                HttpOnly = false,
                Secure = false,
                SameSite = SameSiteMode.Strict,
                Path = "/"
            });
            Response.Cookies.Delete("auth_token");

            return RedirectToPage("/Login");
        }
    }
}
