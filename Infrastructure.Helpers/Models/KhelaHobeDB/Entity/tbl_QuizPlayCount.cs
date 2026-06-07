using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public class tbl_QuizPlayCount
    {
        public long Id { get; set; }
        public string? Msisdn { get; set; }
        public int? Count { get; set; }
        public DateTime? TimeStamp { get; set; }
        public string? ServiceName { get; set; }
    }
}
