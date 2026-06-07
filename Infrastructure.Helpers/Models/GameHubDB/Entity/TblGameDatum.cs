using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class TblGameDatum
{
    public long Id { get; set; }

    public string? Score1 { get; set; }

    public string? Score2 { get; set; }

    public string? Score3 { get; set; }

    public string? Score4 { get; set; }

    public string? GameName { get; set; }

    public string? Msisdn { get; set; }

    public int? Duration { get; set; }

    public DateTime? PlayDate { get; set; }

    public string? Status { get; set; }

    public DateTime? Lastpayment { get; set; }
}
