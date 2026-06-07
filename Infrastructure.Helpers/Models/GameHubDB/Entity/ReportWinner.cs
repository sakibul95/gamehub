using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class ReportWinner
{
    public long Id { get; set; }

    public int Msisdn { get; set; }

    public DateOnly? Date { get; set; }

    public int TimeTaken { get; set; }

    public int RoundNumber { get; set; }

    public int Score { get; set; }

    public int Winner { get; set; }

    public bool? IsPrizeGiven { get; set; }

    public string? PrizeDetails { get; set; }

    public DateOnly? PrizeGivenDate { get; set; }

    public int? PrizeAmount { get; set; }

    public int Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UserId { get; set; }

    public virtual ICollection<ReportFollowuplog> ReportFollowuplogs { get; set; } = new List<ReportFollowuplog>();

    public virtual AuthUser? User { get; set; }
}
