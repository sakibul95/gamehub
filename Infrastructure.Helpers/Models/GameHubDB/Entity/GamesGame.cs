using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class GamesGame
{
    public long Id { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string Title { get; set; } = null!;

    public string? Slug { get; set; }

    public string? Description { get; set; }

    public string? Instructions { get; set; }

    public string Source { get; set; } = null!;

    public string Thumb1 { get; set; } = null!;

    public string Thumb2 { get; set; } = null!;

    public string Url { get; set; } = null!;

    public int Width { get; set; }

    public int Height { get; set; }

    public string Tags { get; set; } = null!;

    public int Views { get; set; }

    public int Upvote { get; set; }

    public int Downvote { get; set; }

    public bool Status { get; set; }

    public bool IsFeatured { get; set; }

    public bool HotGames { get; set; }

    public int? CreatedById { get; set; }

    public int? UpdatedById { get; set; }

    public virtual AuthUser? CreatedBy { get; set; }

    public virtual ICollection<GamesGamesCategory> GamesGamesCategories { get; set; } = new List<GamesGamesCategory>();

    public virtual AuthUser? UpdatedBy { get; set; }
}
