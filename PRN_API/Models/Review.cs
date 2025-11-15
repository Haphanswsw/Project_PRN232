using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PRN_API.Models;

public partial class Review
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public int CustomerId { get; set; }

    public int ArtistId { get; set; }

    public byte Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime? CreatedAt { get; set; }

    [JsonIgnore]
    public virtual User Artist { get; set; } = null!;

    [JsonIgnore]
    public virtual Booking Booking { get; set; } = null!;

    [JsonIgnore]
    public virtual User Customer { get; set; } = null!;
}
