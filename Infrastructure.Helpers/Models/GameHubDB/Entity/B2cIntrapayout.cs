using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class B2cIntrapayout
{
    public long Id { get; set; }

    public string TrxId { get; set; } = null!;

    public string PayoutId { get; set; } = null!;

    public string PayoutType { get; set; } = null!;

    public string TransactionStatus { get; set; } = null!;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = null!;

    public DateTime CompletedTime { get; set; }

    public string TransferType { get; set; } = null!;

    public string TransactionReference { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}
