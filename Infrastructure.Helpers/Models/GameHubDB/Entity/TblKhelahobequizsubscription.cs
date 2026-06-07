using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class TblKhelahobequizsubscription
{
    public long Id { get; set; }

    public string? Msisdn { get; set; }

    public DateTime? RegDate { get; set; }

    public DateTime? ReactivationDate { get; set; }

    public DateTime? DeactivationDate { get; set; }

    public int? RegStatus { get; set; }

    public DateTime? LastLimitDate { get; set; }

    public DateTime? TimeStamp { get; set; }

    public int? RegistrationType { get; set; }

    public int? ReistrationMedium { get; set; }

    public DateTime? LastChargeDate { get; set; }

    public string? SubscriptionRequestId { get; set; }

    public int? IsValidate { get; set; }

    public string? ServiceType { get; set; }

    public string? Payer { get; set; }
}
