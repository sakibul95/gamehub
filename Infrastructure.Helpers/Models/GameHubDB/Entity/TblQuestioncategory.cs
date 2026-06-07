using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class TblQuestioncategory
{
    public string Id { get; set; } = null!;

    public string? Category { get; set; }

    public DateTime? TimeStamp { get; set; }

    public string? CategoryEng { get; set; }

    public string? ImageUrl { get; set; }
}
