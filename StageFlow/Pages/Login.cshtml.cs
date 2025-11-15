using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StageFlow.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            // Mock authentication for now - in real app, this would call the API
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Please enter email and password.";
                return Page();
            }

            var role = Email.Contains("artist") ? "artist" : "customer";
            var user = new { Id = 1, Email, Name = "User Demo", Role = role };

            // Store user in session instead of localStorage
            HttpContext.Session.SetString("user", System.Text.Json.JsonSerializer.Serialize(user));

            if (role == "artist")
            {
                return RedirectToPage("/ArtistDashboard");
            }
            else
            {
                return RedirectToPage("/Discovery");
            }
        }
    }
}
