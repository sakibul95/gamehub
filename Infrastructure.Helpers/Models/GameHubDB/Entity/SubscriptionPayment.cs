using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class SubscriptionPayment
{
    public long Id { get; set; }

    public string PaymentId { get; set; } = null!;

    public int? Mode { get; set; }

    public DateTime? PaymentCreateTime { get; set; }

    public DateTime? PaymentExecuteTime { get; set; }

    public double? Amount { get; set; }

    public string? Currency { get; set; }

    public string? Intent { get; set; }

    public string? MerchantInvoice { get; set; }

    public string? TransactionStatus { get; set; }

    public string? VerificationStatus { get; set; }

    public string? PayerReference { get; set; }

    public string? StatusCode { get; set; }

    public string? StatusMessage { get; set; }

    public string? TrxId { get; set; }

    public string MerchantInvoiceNumber { get; set; } = null!;
}
