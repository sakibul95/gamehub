using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class ReportActivitylog
{
    public long Id { get; set; }

    public int? Msisdn { get; set; }

    public DateOnly? Date { get; set; }

    public string? SourceUrl { get; set; }

    public string? PageName { get; set; }

    public string? Cid { get; set; }

    public string? Useragent { get; set; }

    public int? Count { get; set; }

    public string? Ip { get; set; }

    public int? Company { get; set; }
}
