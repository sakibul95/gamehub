using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class QuizScheduleSpecial
{
    public int Id { get; set; }

    public string Msisdn { get; set; } = null!;

    public TimeOnly RunTime { get; set; }

    public DateOnly? LastExecutedDate { get; set; }
}
