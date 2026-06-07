using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public class Sessiondatum
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Msisdn { get; set; }
        public string ServiceName { get; set; }
        public DateTime TimeStamp { get; set; }
    }
}
