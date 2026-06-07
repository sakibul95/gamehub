using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class TblSubVerifByRequestIdresponse
{
    public int? Id { get; set; }

    public string? CreatedAt { get; set; }

    public string? ModifiedAt { get; set; }

    public string? SubscriptionRequestId { get; set; }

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

    public string? StartDate { get; set; }

    public string? ExpiryDate { get; set; }

    public int? MerchantId { get; set; }

    public string? PayerType { get; set; }

    public string? Payer { get; set; }

    public string? Currency { get; set; }

    public string? NextPaymentDate { get; set; }

    public string? Status { get; set; }

    public string? SubscriptionReference { get; set; }

    public string? ExtraParams { get; set; }

    public string? CancelledBy { get; set; }

    public string? CancelledTime { get; set; }

    public bool? Enabled { get; set; }

    public bool? Active { get; set; }

    public bool? Expired { get; set; }

    public string? Rrule { get; set; }

    public string? Reason { get; set; }

    public string? ErrorCode { get; set; }

    public DateTime? TimeStamp { get; set; }
}
