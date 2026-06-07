using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public class TblContactMessage
    {
        public long Id { get; set; }
        public string Msisdn { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public DateTime? Timestamp { get; set; }
        public string Status { get; set; }
    }
}
