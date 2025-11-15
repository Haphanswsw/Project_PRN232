using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PRN_API.Models;

public partial class AuditLog
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string Action { get; set; } = null!;

    public string TargetTable { get; set; } = null!;

    public int TargetId { get; set; }

    public DateTime CreatedAt { get; set; }

    [JsonIgnore]
    public virtual User? User { get; set; }
}
