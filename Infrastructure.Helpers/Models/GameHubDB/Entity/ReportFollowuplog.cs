using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class ReportFollowuplog
{
    public long Id { get; set; }

    public int? IsPrizeGiven { get; set; }

    public string? PrizeDetails { get; set; }

    public DateOnly? PrizeGivenDate { get; set; }

    public string? Message { get; set; }

    public int Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? WinnerId { get; set; }

    public virtual ReportWinner? Winner { get; set; }
}
