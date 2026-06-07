using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class TblKhelahobebanner
{
    public long Id { get; set; }

    public string? ImageName { get; set; }

    public DateTime? TimeStamp { get; set; }

    public string? ImageUrl { get; set; }

    public string? Type { get; set; }

    public string? PageName { get; set; }
}
