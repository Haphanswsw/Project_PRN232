using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StageFlow.Models;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace StageFlow.Pages
{
    public class LoginModel : PageModel
    {
        private readonly HttpClient _httpClient;

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        public LoginModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Please enter email and password.";
                return Page();
            }

            var loginRequest = new
            {
                Email = Email,
                Password = Password
            };

            string json = JsonSerializer.Serialize(loginRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync("http://localhost:5293/api/users/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    var authResponse = JsonSerializer.Deserialize<AuthResponse>(responseBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (authResponse?.Success == true)
                    {
                        // Store token in cookie (remove HttpOnly so JavaScript can access it)
                        Response.Cookies.Append("auth_token", authResponse.Token, new CookieOptions
                        {
                            HttpOnly = false, // Allow JavaScript to read this cookie
                            Secure = false, // Set to true in production (HTTPS)
                            SameSite = SameSiteMode.Strict,
                            Path = "/", // Must match logout path
                            Expires = DateTime.Now.AddHours(1) // Match token expiry
                        });

                        // Store user in session
                        HttpContext.Session.SetString("user", JsonSerializer.Serialize(authResponse.User));

                        // Redirect based on role
                        if (authResponse.User?.Role == "artist")
                        {
                            return RedirectToPage("/ArtistDashboard");
                        }
                        else if (authResponse.User?.Role == "admin")
                        {
                            return RedirectToPage("/AdminDashboard");
                        }
                        else
                        {
                            return RedirectToPage("/Discovery");
                        }
                    }
                    else
                    {
                        ErrorMessage = authResponse?.Message ?? "Login failed.";
                        return Page();
                    }
                }
                else
                {
                    ErrorMessage = "Invalid email or password.";
                    return Page();
                }
            }
            catch (Exception)
            {
                ErrorMessage = "An error occurred while connecting to the server. Please try again.";
                return Page();
            }
        }
    }
}
