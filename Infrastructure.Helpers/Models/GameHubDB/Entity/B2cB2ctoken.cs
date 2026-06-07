using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class B2cB2ctoken
{
    public long Id { get; set; }

    public string StatusCode { get; set; } = null!;

    public string StatusMessage { get; set; } = null!;

    public string IdToken { get; set; } = null!;

    public string TokenType { get; set; } = null!;

    public int ExpiresIn { get; set; }

    public string RefreshToken { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? ExpiresAt { get; set; }
}
