using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public class TblQuizstarlivevideoquizschedule
    {
        public TblQuizstarlivevideoquizschedule()
        {
            TblQuizstarlivevideoquizscheduledetails = new HashSet<TblQuizstarlivevideoquizscheduledetail>();
        }

        public long Id { get; set; }
        public string LiveQuizName { get; set; }
        public DateTime? ScheduledDateTime { get; set; }
        public DateTime? TimeStamp { get; set; }
        public int? NumberOfQuestions { get; set; }
        public string VideoName { get; set; }
        public int? Status { get; set; }
        public decimal? Duration { get; set; }
        public string EntryBy { get; set; }

        public virtual ICollection<TblQuizstarlivevideoquizscheduledetail> TblQuizstarlivevideoquizscheduledetails { get; set; }
    }
}
