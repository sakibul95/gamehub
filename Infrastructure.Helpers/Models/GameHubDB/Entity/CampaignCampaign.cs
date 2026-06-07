using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class CampaignCampaign
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string? Service { get; set; }

    public string CampaignType { get; set; } = null!;

    public string Status { get; set; } = null!;

    public double? Payout { get; set; }

    public string? Url { get; set; }

    public int? ConversionCount { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? VendorId { get; set; }

    public string CampaignIdType { get; set; } = null!;

    public long? CampaignPageId { get; set; }

    public DateTime? DeletedAt { get; set; }

    public bool IsDeleted { get; set; }

    public virtual CampaignCampaigntype? CampaignPage { get; set; }

    public virtual ICollection<SubscriptionSubscription> SubscriptionSubscriptions { get; set; } = new List<SubscriptionSubscription>();

    public virtual CampaignAdnetwork? Vendor { get; set; }
}
