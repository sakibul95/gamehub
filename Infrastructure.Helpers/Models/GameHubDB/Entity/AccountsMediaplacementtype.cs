using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class AccountsMediaplacementtype
{
    public long Id { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? Name { get; set; }

    public string? Placement { get; set; }

    public string? Details { get; set; }

    public int? CreatedById { get; set; }

    public int? UpdatedById { get; set; }

    public virtual ICollection<AccountsMedium> AccountsMedia { get; set; } = new List<AccountsMedium>();

    public virtual AuthUser? CreatedBy { get; set; }

    public virtual AuthUser? UpdatedBy { get; set; }
}
