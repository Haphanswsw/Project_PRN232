using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PRN_API.Models;

public partial class ArtistProfile
{
    public int? Id { get; set; }

    public int UserId { get; set; }

    public string StageName { get; set; } = null!;

    public string? Genres { get; set; }

    public decimal PricePerHour { get; set; }

    public string? Location { get; set; }

    public decimal? RatingAvg { get; set; }

    public byte? ExperienceYears { get; set; }

    public string? SocialLinks { get; set; }

    [JsonIgnore]
    public virtual User? User { get; set; }
}
