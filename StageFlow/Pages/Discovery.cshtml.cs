using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StageFlow.Pages
{
    public class DiscoveryModel : PageModel
    {
        public List<ArtistViewModel> Artists { get; set; } = new();

        public class ArtistViewModel
        {
            public int Id { get; set; }
            public string StageName { get; set; } = string.Empty;
            public string Genres { get; set; } = string.Empty;
            public string PricePerHour { get; set; } = string.Empty;
            public string RatingAvg { get; set; } = string.Empty;
            public string AvatarUrl { get; set; } = string.Empty;
        }

        public IActionResult OnGet()
        {
            // Note: Discovery page should be accessible to all, including anonymous users
            // to browse artists. Only booking/booking pages need authentication

            // Mock data - in real app, this would come from database/API
            Artists = new List<ArtistViewModel>
            {
                new() { Id = 1, StageName = "Nhạc sĩ Vàng", Genres = "Pop, Ballad", PricePerHour = "500.000", RatingAvg = "4.9", AvatarUrl = "https://via.placeholder.com/300x300/fbbf24/000000?text=Artist+1" },
                new() { Id = 2, StageName = "DJ Thảo", Genres = "Electronic, Hip Hop", PricePerHour = "1.000.000", RatingAvg = "4.8", AvatarUrl = "https://via.placeholder.com/300x300/f59e0b/000000?text=DJ+Thao" },
                new() { Id = 3, StageName = "Ca sĩ Minh", Genres = "Rock, Alternative", PricePerHour = "700.000", RatingAvg = "4.7", AvatarUrl = "https://via.placeholder.com/300x300/fbbf24/000000?text=Singer+Minh" },
                new() { Id = 4, StageName = "Pianist Linh", Genres = "Classical, Jazz", PricePerHour = "800.000", RatingAvg = "5.0", AvatarUrl = "https://via.placeholder.com/300x300/f59e0b/000000?text=Pianist" },
                new() { Id = 5, StageName = "Band Rock N Roll", Genres = "Rock, Metal", PricePerHour = "1.500.000", RatingAvg = "4.6", AvatarUrl = "https://via.placeholder.com/300x300/fbbf24/000000?text=Rock+Band" },
                new() { Id = 6, StageName = "Ca sĩ Hương", Genres = "Ballad, Pop", PricePerHour = "600.000", RatingAvg = "4.9", AvatarUrl = "https://via.placeholder.com/300x300/f59e0b/000000?text=Singer+Huong" }
            };

            return Page();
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

            // Also try deleting via Delete method as backup
            Response.Cookies.Delete("auth_token");

            // Redirect to login
            return RedirectToPage("/Login");
        }
    }
}
