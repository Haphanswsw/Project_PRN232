using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using StageFlow.Models;

namespace StageFlow.Pages
{
    public class ReviewRequest
    {
        public int BookingId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
    }

    public class MyBookingsModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public User? CurrentUser { get; set; }
        public List<BookingViewModel> UserBookings { get; set; } = new();

        public MyBookingsModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public class BookingViewModel
        {
            public int Id { get; set; }
            public int ArtistId { get; set; }
            public string ArtistName { get; set; } = string.Empty;
            public string StageName { get; set; } = string.Empty;
            public string EventTitle { get; set; } = string.Empty;
            public string EventLocation { get; set; } = string.Empty;
            public DateTime StartTime { get; set; }
            public DateTime EndTime { get; set; }
            public string Status { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public DateTime CreatedAt { get; set; }
            public bool HasReview { get; set; }
        }

        public async Task<IActionResult> OnGet()
        {
            var userJson = HttpContext.Session.GetString("user");
            if (string.IsNullOrEmpty(userJson))
            {
                return RedirectToPage("/Login");
            }

            CurrentUser = JsonSerializer.Deserialize<User>(userJson);
            await LoadUserBookings();

            var successMessage = TempData["SuccessMessage"] as string;
            if (!string.IsNullOrEmpty(successMessage))
            {
                ViewData["SuccessMessage"] = successMessage;
            }

            return Page();
        }

        private async Task LoadUserBookings()
        {
            try
            {
                var token = Request.Cookies["auth_token"];
                if (string.IsNullOrEmpty(token))
                {
                    UserBookings = new List<BookingViewModel>();
                    return;
                }

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync("http://localhost:5293/api/Bookings/my-bookings");

                if (response.IsSuccessStatusCode)
                {
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    var bookingData = JsonSerializer.Deserialize<List<dynamic>>(jsonResponse,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (bookingData != null)
                    {
                        UserBookings = bookingData.Select(b =>
                        {
                            string artistName = b.GetProperty("artistName")?.GetString() ?? "Unknown Artist";

                            return new BookingViewModel
                            {
                                Id = b.GetProperty("id").GetInt32(),
                                ArtistId = b.GetProperty("artistId").GetInt32(),
                                EventTitle = b.GetProperty("eventTitle").GetString() ?? "",
                                EventLocation = b.GetProperty("eventLocation").GetString() ?? "",
                                StartTime = b.GetProperty("startTime").GetDateTime(),
                                EndTime = b.GetProperty("endTime").GetDateTime(),
                                Status = b.GetProperty("status").GetString() ?? "",
                                Price = b.GetProperty("price").GetDecimal(),
                                CreatedAt = b.GetProperty("createdAt").GetDateTime(),
                                ArtistName = artistName,
                                StageName = artistName,
                                HasReview = false
                            };
                        }).ToList();

                        await CheckReviewsForBookings(token);
                    }
                }
                else
                {
                    UserBookings = new List<BookingViewModel>();
                }
            }
            catch (Exception)
            {
                UserBookings = new List<BookingViewModel>();
            }
        }

        private async Task CheckReviewsForBookings(string token)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var reviewsResponse = await _httpClient.GetAsync("http://localhost:5293/api/Reviews/my-reviews");

                if (reviewsResponse.IsSuccessStatusCode)
                {
                    var reviewsJson = await reviewsResponse.Content.ReadAsStringAsync();
                    var reviewsData = JsonSerializer.Deserialize<List<dynamic>>(reviewsJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (reviewsData != null)
                    {
                        var reviewedBookingIds = new HashSet<int>();
                        foreach (var r in reviewsData)
                        {
                            JsonElement bookingIdProp;
                            if (r.TryGetProperty("bookingId", out bookingIdProp))
                            {
                                reviewedBookingIds.Add(bookingIdProp.GetInt32());
                            }
                        }

                        foreach (var booking in UserBookings.Where(b => reviewedBookingIds.Contains(b.Id)))
                        {
                            booking.HasReview = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking reviews: {ex.Message}");
            }
        }

        public async Task<IActionResult> OnPostCompleteBooking(int bookingId)
        {
            try
            {
                var token = Request.Cookies["auth_token"];
                if (string.IsNullOrEmpty(token))
                {
                    TempData["ErrorMessage"] = "Vui lòng đăng nhập lại.";
                    return RedirectToPage();
                }

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.PutAsJsonAsync($"http://localhost:5293/api/Bookings/{bookingId}/status",
                    new { Status = "Completed" });

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Booking đã được đánh dấu hoàn thành! Bạn có thể đánh giá nghệ sĩ bây giờ.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Có lỗi xảy ra khi hoàn thành booking.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error completing booking {bookingId}: {ex.Message}");
                TempData["ErrorMessage"] = "Có lỗi kết nối.";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostSubmitReview(int bookingId, int rating, string comment)
        {
            try
            {
                var token = Request.Cookies["auth_token"];
                if (string.IsNullOrEmpty(token))
                {
                    TempData["ErrorMessage"] = "Vui lòng đăng nhập lại.";
                    return RedirectToPage();
                }

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var reviewRequest = new ReviewRequest
                {
                    BookingId = bookingId,
                    Rating = rating,
                    Comment = comment ?? ""
                };

                var response = await _httpClient.PostAsJsonAsync("http://localhost:5293/api/Reviews/create", reviewRequest);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Đánh giá của bạn đã được gửi thành công!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Có lỗi xảy ra khi lưu đánh giá.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error submitting review {bookingId}: {ex.Message}");
                TempData["ErrorMessage"] = "Có lỗi kết nối.";
            }

            return RedirectToPage();
        }

        public IActionResult OnPostLogout()
        {
            HttpContext.Session.Clear();

            Response.Cookies.Append("auth_token", "", new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(-1),
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Strict,
                Path = "/"
            });

            Response.Cookies.Delete("auth_token");

            return RedirectToPage("/Login");
        }
    }
}
