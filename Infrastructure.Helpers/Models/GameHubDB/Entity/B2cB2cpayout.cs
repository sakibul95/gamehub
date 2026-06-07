using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class B2cB2cpayout
{
    public long Id { get; set; }

    public string TrxId { get; set; } = null!;

    public string PayoutId { get; set; } = null!;

    public string PayoutType { get; set; } = null!;

    public string TransactionStatus { get; set; } = null!;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = null!;

    public string MerchantInvoiceNumber { get; set; } = null!;

    public DateTime CompletedTime { get; set; }

    public string SenderMsisdn { get; set; } = null!;

    public string ReceiverMsisdn { get; set; } = null!;

    public decimal B2cFee { get; set; }

    public string TransactionReference { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}
