using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class WebhookWebhookhourlysummery
{
    public long Id { get; set; }

    public DateOnly? Date { get; set; }

    public DateTime? HourSlot { get; set; }

    public int SuccessPayment { get; set; }

    public int OrganicSuccessPayment { get; set; }

    public int FailedPayment { get; set; }

    public int SubscriptionFailedPayment { get; set; }

    public int RenewFailedPayment { get; set; }

    public int Subscription { get; set; }

    public int Churn { get; set; }

    public int SameDayChurn { get; set; }

    public int OrganicChurn { get; set; }

    public int PaidChurn { get; set; }

    public int PaymentRefund { get; set; }

    public int PaidSubscription { get; set; }

    public int OrganicPaidSubscription { get; set; }

    public int OrganicSubscription { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
