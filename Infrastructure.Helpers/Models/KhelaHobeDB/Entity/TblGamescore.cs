using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public class TblGamescore
    {
        public long Id { get; set; }
        public string Msisdn { get; set; }
        public DateTime? Timestamp { get; set; }
        public bool? Issolved { get; set; }
        public string P1 { get; set; }
        public string P2 { get; set; }
        public string P3 { get; set; }
        public string P4 { get; set; }
    }
}
