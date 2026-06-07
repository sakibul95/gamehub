using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.RoktodanDB
{
    public class roktodan_userInfo
    {
        public long? Id { get; set; }
        public string name { get; set; }
        public DateTime? TimeStamp { get; set; }
        public string? bloodgroup { get; set; }
        public string? gender { get; set; }
        public string? address { get; set; }
        public string? msisdn { get; set; }
        public string? accType { get; set; }
        public int? division_id { get; set; }
        public int? district_id { get; set; }
        public int? upozila_id { get; set; }
        public DateTime? dob { get; set; }
        public DateTime? last_blood_donate { get; set; }
    }
}



