using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class GamesCategory
{
    public long Id { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string Name { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public int? CreatedById { get; set; }

    public int? UpdatedById { get; set; }

    public virtual AuthUser? CreatedBy { get; set; }

    public virtual ICollection<GamesGamesCategory> GamesGamesCategories { get; set; } = new List<GamesGamesCategory>();

    public virtual AuthUser? UpdatedBy { get; set; }
}
