using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public  class TblWordlibrary
    {
        public long Id { get; set; }
        public string Word { get; set; }
        public string Hint { get; set; }
        public DateTime? Timestamp { get; set; }
        public string ExtraP1 { get; set; }
    }
}
