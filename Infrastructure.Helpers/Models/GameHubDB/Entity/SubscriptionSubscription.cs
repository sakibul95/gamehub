using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class SubscriptionSubscription
{
    public long Id { get; set; }

    public int? SubscriptionId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public string SubscriptionRequestId { get; set; } = null!;

    public int? RequesterId { get; set; }

    public int? ServiceId { get; set; }

    public string? PaymentType { get; set; }

    public string? SubscriptionType { get; set; }

    public string? AmountQueryUrl { get; set; }

    public double? Amount { get; set; }

    public string? FirstPaymentAmount { get; set; }

    public bool? MaxCapRequired { get; set; }

    public string? MaxCapAmount { get; set; }

    public string? Frequency { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public int? MerchantId { get; set; }

    public string? PayerType { get; set; }

    public string? Payer { get; set; }

    public string? Currency { get; set; }

    public DateOnly? NextPaymentDate { get; set; }

    public string? Status { get; set; }

    public string? SubscriptionReference { get; set; }

    public string? ExtraParams { get; set; }

    public string? CancelledBy { get; set; }

    public DateTime? CancelledTime { get; set; }

    public bool? Enabled { get; set; }

    public bool? Active { get; set; }

    public bool? Expired { get; set; }

    public string? Rrule { get; set; }

    public bool? Verified { get; set; }

    public DateTime? CreatedAt1 { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UserId { get; set; }

    public string? Msisdn { get; set; }

    public string? Type { get; set; }

    public long? CampaignId { get; set; }

    public string? ClickId { get; set; }

    public string? Source { get; set; }

    public bool? IsPassback { get; set; }

    public bool? FirstPaymentVerify { get; set; }

    public DateOnly? LastPayment { get; set; }

    public DateOnly? NextPayment { get; set; }

    public int? PaymentId { get; set; }

    public string? PaymentStatus { get; set; }

    public string? CampaignUrl { get; set; }

    public bool? PassbackChecked { get; set; }

    public virtual CampaignCampaign? Campaign { get; set; }

    public virtual AuthUser? User { get; set; }
}
