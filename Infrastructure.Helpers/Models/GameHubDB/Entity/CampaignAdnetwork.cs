using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class CampaignAdnetwork
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string Description { get; set; } = null!;

    public string? PassbackUrl { get; set; }

    public string ClickIdName { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool PostbackStatus { get; set; }

    public DateTime? DeletedAt { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<CampaignCampaign> CampaignCampaigns { get; set; } = new List<CampaignCampaign>();
}
