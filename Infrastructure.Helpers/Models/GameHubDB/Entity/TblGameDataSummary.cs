using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class TblGameDataSummary
{
    public long Id { get; set; }

    public string? BestScore1 { get; set; }

    public string? BestScore2 { get; set; }

    public string? BestScore3 { get; set; }

    public string? BestScore4 { get; set; }

    public string? GameName { get; set; }

    public string? Msisdn { get; set; }

    public int? Duration { get; set; }

    public DateTime? PlayDate { get; set; }

    public string? Status { get; set; }

    public DateTime? Lastpaymnet { get; set; }
}
