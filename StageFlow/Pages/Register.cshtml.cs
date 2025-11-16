using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StageFlow.Models;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace StageFlow.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly HttpClient _httpClient;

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

        public RegisterModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost()
        {
            if (string.IsNullOrEmpty(FullName) || string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(Role))
            {
                ErrorMessage = "Please fill in all required fields.";
                return Page();
            }

            var registerRequest = new
            {
                Email = Email,
                FullName = FullName,
                Phone = Phone,
                Password = Password,
                Role = Role
            };

            string json = JsonSerializer.Serialize(registerRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync("http://localhost:5293/api/users/register", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();
                    var authResponse = JsonSerializer.Deserialize<AuthResponse>(responseBody, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (authResponse?.Success == true)
                    {
                        // Store token in cookie (allow JavaScript access)
                        Response.Cookies.Append("auth_token", authResponse.Token, new CookieOptions
                        {
                            HttpOnly = false, // Allow JavaScript to access
                            Secure = false, // Set to true in production (HTTPS)
                            SameSite = SameSiteMode.Strict,
                            Path = "/", // Match login path
                            Expires = DateTime.Now.AddHours(1)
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
                        ErrorMessage = authResponse?.Message ?? "Registration failed.";
                        return Page();
                    }
                }
                else
                {
                    ErrorMessage = "Registration failed. Please try again.";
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
