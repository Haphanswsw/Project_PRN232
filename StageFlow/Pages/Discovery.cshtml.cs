using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace StageFlow.Pages
{
    public class DiscoveryModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public List<ArtistViewModel> Artists { get; set; } = new();

        public string ErrorMessage { get; set; } = string.Empty;

        public string SearchTerm { get; set; } = string.Empty;
        public string SelectedGenre { get; set; } = string.Empty;
        public string SelectedPrice { get; set; } = string.Empty;

        public DiscoveryModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public class ArtistViewModel
        {
            public int Id { get; set; }
            public int UserId { get; set; }
            public string StageName { get; set; } = string.Empty;
            public string Genres { get; set; } = string.Empty;
            public string PricePerHour { get; set; } = string.Empty;
            public string RatingAvg { get; set; } = string.Empty;
            public string AvatarUrl { get; set; } = string.Empty;
        }

        public async Task<IActionResult> OnGet(string search = null, string genre = null, string price = null)
        {
            SearchTerm = search ?? string.Empty;
            SelectedGenre = genre ?? string.Empty;
            SelectedPrice = price ?? string.Empty;

            // Note: Discovery page should be accessible to all, including anonymous users
            // to browse artists. Only booking pages need authentication

            await LoadArtistsFromApi();

            // Calculate live ratings from reviews for all artists
            await CalculateLiveRatingsForAllArtists();

            return Page();
        }

        private async Task LoadArtistsFromApi()
        {
            try
            {
                var apiUrl = "http://localhost:5293/api/ArtistProfiles";
                var response = await _httpClient.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();

                    // Deserialize the API response to ArtistProfile objects
                    var artistProfiles = JsonSerializer.Deserialize<List<ArtistProfileViewModel>>(jsonResponse,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (artistProfiles != null)
                    {
                        // Map to ArtistViewModel for UI
                        var mappedArtists = artistProfiles.Select(p => {
                            // Debug lại
                            var userId = p.User?.Id;
                            var userAvatar = p.User?.AvatarUrl;
                            Console.WriteLine($"Artist {p.StageName} (user_id={p.UserId}): User.Id={userId}, User.AvatarUrl='{userAvatar}'");
                            return new ArtistViewModel
                            {
                                Id = p.Id,
                                UserId = p.UserId, // Store UserId for rating calculations
                                StageName = p.StageName ?? "Unknown Artist",
                                Genres = p.Genres ?? "Various",
                                PricePerHour = p.PricePerHour.ToString("N0").Replace(",", "."), // Format as 500.000
                                RatingAvg = p.RatingAvg?.ToString("0.0") ?? "0.0",
                                AvatarUrl = p.User?.AvatarUrl ?? "https://img.freepik.com/premium-vector/vector-illustration-singer-avatar_558677-930.jpg"
                            };
                        });

                        // Apply client-side filtering if filters are provided
                        if (!string.IsNullOrEmpty(SearchTerm))
                        {
                            mappedArtists = mappedArtists.Where(a =>
                                a.StageName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                                (!string.IsNullOrEmpty(a.Genres) && a.Genres.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)));
                        }

                        if (!string.IsNullOrEmpty(SelectedGenre) && SelectedGenre != "Tất cả thể loại")
                        {
                            mappedArtists = mappedArtists.Where(a =>
                                !string.IsNullOrEmpty(a.Genres) && a.Genres.Contains(SelectedGenre));
                        }

                        if (!string.IsNullOrEmpty(SelectedPrice) && SelectedPrice != "Giá: Tất cả")
                        {
                            mappedArtists = mappedArtists.Where(a => ApplyPriceFilter(a, SelectedPrice));
                        }

                        Artists = mappedArtists.ToList();
                    }
                }
                else
                {
                    // Fallback to empty list, log error but don't show to user
                    Artists = new List<ArtistViewModel>();
                    ErrorMessage = "Không thể tải danh sách nghệ sĩ từ server.";
                }
            }
            catch (Exception)
            {
                // Fallback to empty list on any error
                Artists = new List<ArtistViewModel>();
                ErrorMessage = "Lỗi kết nối server. Vui lòng thử lại sau.";
            }
        }

        // API response model matching ArtistProfile structure
        private class ArtistProfileViewModel
        {
            public int Id { get; set; }
            public int UserId { get; set; }
            public string StageName { get; set; } = string.Empty;
            public string Genres { get; set; } = string.Empty;
            public decimal PricePerHour { get; set; }
            public decimal? RatingAvg { get; set; }
            public UserViewModel User { get; set; }
        }

        private class UserViewModel
        {
            public int Id { get; set; }
            public string AvatarUrl { get; set; } = string.Empty;
        }

        private async Task CalculateLiveRatingsForAllArtists()
        {
            try
            {
                Console.WriteLine($"[DISCOVERY] Calculating live ratings for {Artists.Count} artists");

                // Process artists in parallel to improve performance
                var ratingTasks = Artists.Select(async artist =>
                {
                    try
                    {
                        var rating = await CalculateRatingForArtist(artist);
                        return (Artist: artist, Rating: rating);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[DISCOVERY] Error calculating rating for artist {artist.Id}: {ex.Message}");
                        return (Artist: artist, Rating: "0.0");
                    }
                });

                var results = await Task.WhenAll(ratingTasks);

                foreach (var (artist, rating) in results)
                {
                    artist.RatingAvg = rating;
                    Console.WriteLine($"[DISCOVERY] Artist {artist.StageName} (ID: {artist.Id}): Rating = {rating}");
                }

                Console.WriteLine($"[DISCOVERY] Finished calculating ratings for all artists");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DISCOVERY] Error in CalculateLiveRatingsForAllArtists: {ex.Message}");
                // Keep existing ratings if error occurs
            }
        }

        private async Task<string> CalculateRatingForArtist(ArtistViewModel artist)
        {
            try
            {
                if (artist.UserId == 0)
                {
                    Console.WriteLine($"[DISCOVERY] No user ID for artist {artist.Id}");
                    return "0.0";
                }

                // Fetch reviews for this artist user
                var apiUrl = $"http://localhost:5293/api/Reviews/artist/{artist.UserId}";
                var response = await _httpClient.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var reviews = JsonSerializer.Deserialize<List<dynamic>>(jsonResponse,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (reviews != null && reviews.Count > 0)
                    {
                        var totalRating = reviews.Sum(r =>
                        {
                            JsonElement jElement = (JsonElement)r;
                            var obj = JsonSerializer.Deserialize<Dictionary<string, object>>(jElement.ToString());
                            return decimal.Parse(obj["rating"].ToString());
                        });

                        var avgRating = Math.Round(totalRating / reviews.Count, 1);
                        return avgRating.ToString("0.0");
                    }
                }
                else
                {
                    Console.WriteLine($"[DISCOVERY] Reviews API failed for artist {artist.UserId}: {response.StatusCode}");
                }

                return "0.0";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DISCOVERY] Error calculating rating for artist {artist.Id}: {ex.Message}");
                return "0.0";
            }
        }

        private bool ApplyPriceFilter(ArtistViewModel artist, string priceFilter)
        {
            // Parse the price from PricePerHour (format: "500.000" -> 500000)
            if (!decimal.TryParse(artist.PricePerHour.Replace(".", "").Replace(",", ""), out decimal price))
            {
                return false;
            }

            switch (priceFilter)
            {
                case "Dưới 500K":
                    return price < 500000;
                case "500K - 1M":
                    return price >= 500000 && price <= 1000000;
                case "Trên 1M":
                    return price > 1000000;
                default:
                    return true;
            }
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
