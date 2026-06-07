using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class AnalyticsRequestsourcelog
{
    public long Id { get; set; }

    public string Path { get; set; } = null!;

    public string Method { get; set; } = null!;

    public DateTime Hour { get; set; }

    public int Count { get; set; }

    public string? LastIp { get; set; }

    public string LastUserAgent { get; set; } = null!;

    public string LastOrigin { get; set; } = null!;

    public DateTime UpdatedAt { get; set; }
}
