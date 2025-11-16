using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StageFlow.Pages
{
    public class ArtistDetailModel : PageModel
    {
        public IActionResult OnGet()
        {
            // Artist detail page can be public for browsing
            return Page();
        }

        public IActionResult OnPostLogout()
        {
            // Clear all session data
            HttpContext.Session.Clear();

            // Clear JWT cookie
            Response.Cookies.Append("auth_token", "", new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(-1),
                HttpOnly = true,
                Path = "/"
            });
            Response.Cookies.Delete("auth_token");

            return RedirectToPage("/Login");
        }
    }
}
