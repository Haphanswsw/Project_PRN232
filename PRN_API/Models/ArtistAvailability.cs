using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PRN_API.Models;

public partial class ArtistAvailability
{
    public int? Id { get; set; }

    public int ArtistId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public bool IsBooked { get; set; }

    public DateTime? CreatedAt { get; set; }

    [JsonIgnore]
    public virtual User? Artist { get; set; }
}
