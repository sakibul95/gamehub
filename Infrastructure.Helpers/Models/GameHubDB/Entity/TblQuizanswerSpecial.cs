using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class TblQuizanswerSpecial
{
    public long Id { get; set; }

    public long? Qid { get; set; }

    public string? Answer { get; set; }

    public string? Msisdn { get; set; }

    public int? IsRight { get; set; }

    public DateTime? TimeStamp { get; set; }

    public int? TimeTaken { get; set; }

    public int? Round { get; set; }

    public string? ServiceName { get; set; }

    public string? Status { get; set; }

    public DateTime? Lastpaymnet { get; set; }
}
