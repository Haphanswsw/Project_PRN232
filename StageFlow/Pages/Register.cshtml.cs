using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StageFlow.Pages
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        public string FullName { get; set; } = string.Empty;

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Phone { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string Role { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            // Mock registration for now - in real app, this would call the API
            if (string.IsNullOrEmpty(FullName) || string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(Role))
            {
                ErrorMessage = "Please fill in all required fields.";
                return Page();
            }

            var user = new
            {
                Id = new Random().Next(1000, 9999),
                Email,
                Name = FullName,
                Phone,
                Role
            };

            // Store user in session instead of localStorage
            HttpContext.Session.SetString("user", System.Text.Json.JsonSerializer.Serialize(user));

            if (Role == "artist")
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
