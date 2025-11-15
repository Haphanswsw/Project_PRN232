using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PRN_API.Models;

public partial class Booking
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int ArtistId { get; set; }

    public string EventTitle { get; set; } = null!;

    public string EventLocation { get; set; } = null!;

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public string Status { get; set; } = null!;

    public decimal Price { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    [JsonIgnore]
    public virtual User Artist { get; set; } = null!;

    [JsonIgnore]
    public virtual User Customer { get; set; } = null!;

    [JsonIgnore]
    public virtual Review? Review { get; set; }
}
