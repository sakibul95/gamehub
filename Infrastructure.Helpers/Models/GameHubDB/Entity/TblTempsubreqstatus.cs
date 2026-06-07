using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class TblTempsubreqstatus
{
    public string? SubscriptionRequestId { get; set; }

    public int? Status { get; set; }
}
