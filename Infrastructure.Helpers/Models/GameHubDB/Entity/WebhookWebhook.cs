using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class WebhookWebhook
{
    public long Id { get; set; }

    public string? Message { get; set; }

    public DateTime TimeStamp { get; set; }

    public string SubscriptionRequestId { get; set; } = null!;

    public long? PaymentId { get; set; }

    public string? PaymentStatus { get; set; }

    public long SubscriptionId { get; set; }

    public string? SubscriptionStatus { get; set; }

    public DateOnly? DueDate { get; set; }

    public DateOnly? NextPaymentDate { get; set; }

    public double? Amount { get; set; }

    public string? TrxId { get; set; }

    public DateTime? TrxDate { get; set; }

    public string? ReverseTrxId { get; set; }

    public double? RefundedAmount { get; set; }

    public DateTime? ReversTrxDate { get; set; }

    public bool? FirstPayment { get; set; }

    public string? CancelledBy { get; set; }

    public string? ErrorCode { get; set; }

    public string? Frequency { get; set; }

    public string? MerchantShortCode { get; set; }

    public string? Payer { get; set; }

    public string? SubscriptionReference { get; set; }

    public bool? IsVerify { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
