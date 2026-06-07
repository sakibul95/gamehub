using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public class TblPointtransaction
    {
        public long Id { get; set; }
        public string Msisdn { get; set; }
        public string Points { get; set; }
        public DateTime? TimeStamp { get; set; }
        public string Types { get; set; }
    }
}
