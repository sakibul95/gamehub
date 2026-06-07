using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public class tbl_QuizAnswer_Special
    {
        public long Id { get; set; }
        public long? QId { get; set; }
        public string? Answer { get; set; }
        public string? Msisdn { get; set; }
        public int? IsRight { get; set; }
        public DateTime? TimeStamp { get; set; }
        public int? TimeTaken { get; set; }
        public int? Round { get; set; }
        public string? ServiceName { get; set; }
        public string? status { get; set; }
        public DateTime? lastpaymnet { get; set; }
    }
}
