using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class CampaignCampaigntype
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string Page { get; set; } = null!;

    public string Image { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<CampaignCampaign> CampaignCampaigns { get; set; } = new List<CampaignCampaign>();
}
