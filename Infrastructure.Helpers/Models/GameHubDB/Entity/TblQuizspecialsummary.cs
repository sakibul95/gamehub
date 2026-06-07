using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class TblQuizspecialsummary
{
    public int Id { get; set; }

    public string? Msisdn { get; set; }

    public int? RightAns { get; set; }

    public DateTime? TimeStamp { get; set; }

    public int? TimeTaken { get; set; }

    public int? Round { get; set; }

    public int? TotalQues { get; set; }

    public string? ServiceName { get; set; }

    public string? Status { get; set; }

    public DateTime? Lastpaymnet { get; set; }
}
