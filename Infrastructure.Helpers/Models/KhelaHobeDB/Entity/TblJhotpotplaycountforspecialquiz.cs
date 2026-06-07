using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public class TblJhotpotplaycountforspecialquiz
    {
        public long Id { get; set; }
        public string FbId { get; set; }
        public int? Count { get; set; }
        public DateTime? TimeStamp { get; set; }
        public string ServiceName { get; set; }
        public string ServiceType { get; set; }
    }
}
