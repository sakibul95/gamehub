using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class AccountsMedium
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string Image { get; set; } = null!;

    public string? ClickUrl { get; set; }

    public int? Priority { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool Status { get; set; }

    public long? MediaPlacementTypeId { get; set; }

    public virtual AccountsMediaplacementtype? MediaPlacementType { get; set; }
}
