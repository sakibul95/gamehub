using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public class TblBkashhappyhour
    {
        public long Id { get; set; }
        public DateTime? Date { get; set; }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public int? Hours { get; set; }
        public string ServiceName { get; set; }
        public int? SlNo { get; set; }
    }
}
