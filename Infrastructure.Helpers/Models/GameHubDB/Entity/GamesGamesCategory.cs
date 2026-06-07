using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class GamesGamesCategory
{
    public long Id { get; set; }

    public long GamesId { get; set; }

    public long CategoryId { get; set; }

    public virtual GamesCategory Category { get; set; } = null!;

    public virtual GamesGame Games { get; set; } = null!;
}
