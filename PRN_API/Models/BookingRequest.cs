using System.ComponentModel.DataAnnotations;

namespace PRN_API.Models;

public class BookingRequest
{
    [Required]
    public int AvailabilitySlotId { get; set; }

    [Required]
    [StringLength(100)]
    public string EventTitle { get; set; } = null!;

    [Required]
    [StringLength(200)]
    public string EventLocation { get; set; } = null!;
}
