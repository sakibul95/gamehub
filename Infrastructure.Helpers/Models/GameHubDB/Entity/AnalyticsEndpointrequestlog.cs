using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class AnalyticsEndpointrequestlog
{
    public long Id { get; set; }

    public string Path { get; set; } = null!;

    public string Method { get; set; } = null!;

    public DateTime Hour { get; set; }

    public int Count { get; set; }
}
