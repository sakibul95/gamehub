using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class SubscriptionBkashsublist
{
    public long Id { get; set; }

    public int? SubscriptionId { get; set; }

    public string? SubscriptionRequestId { get; set; }

    public string? MerchantId { get; set; }

    public string? MerchantShortCode { get; set; }

    public string? Payer { get; set; }

    public string? Amount { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public string? Frequency { get; set; }

    public string? Status { get; set; }

    public string? CancelledBy { get; set; }

    public DateTime? CancelledTime { get; set; }

    public string? ServiceId { get; set; }

    public string? ExtraParams { get; set; }
}
