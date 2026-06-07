using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public class TblQuizstarquestiontimer
    {
        public long Id { get; set; }
        public string TypeName { get; set; }
        public int? QuestionCount { get; set; }
        public string Timer { get; set; }
        public DateTime? TimeStamp { get; set; }
    }
}
