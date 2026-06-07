using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class Topup
{
    public string? SubscriptionRequestId { get; set; }

    public string? Msisdn { get; set; }
}
