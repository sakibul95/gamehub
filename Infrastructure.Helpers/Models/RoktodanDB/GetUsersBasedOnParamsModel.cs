using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.RoktodanDB
{
    public class GetUsersBasedOnParamsModel
    {
        public long? id { get; set; }
        public string? name { get; set; }
        public string? division { get; set; }
        public string? district { get; set; }
        public string? upozela { get; set; }
        public string? msisdn { get; set; }
        public string? group { get; set; }
        public string? dob { get; set; }
        public string? last_blood_donate { get; set; }
        public string? address { get; set; }
    }
}
