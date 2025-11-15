using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PRN_API.Models;

public partial class User
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string? Phone { get; set; }

    public string Role { get; set; } = null!;

    public string? Bio { get; set; }

    public string? AvatarUrl { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string Status { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<ArtistAvailability> ArtistAvailabilities { get; set; } = new List<ArtistAvailability>();

    [JsonIgnore]
    public virtual ArtistProfile? ArtistProfile { get; set; }

    [JsonIgnore]
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    [JsonIgnore]
    public virtual ICollection<Booking> BookingArtists { get; set; } = new List<Booking>();

    [JsonIgnore]
    public virtual ICollection<Booking> BookingCustomers { get; set; } = new List<Booking>();

    [JsonIgnore]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    [JsonIgnore]
    public virtual ICollection<Review> ReviewArtists { get; set; } = new List<Review>();

    [JsonIgnore]
    public virtual ICollection<Review> ReviewCustomers { get; set; } = new List<Review>();
}
