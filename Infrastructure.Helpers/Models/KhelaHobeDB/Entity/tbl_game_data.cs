using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public class tbl_game_data
    {
        public Int64 id { get; set; }
        public string? Score1 { get; set; }
        public string? Score2 { get; set; }
        public string? Score3 { get; set; }
        public string? Score4 { get; set; }
        public string? gameName { get; set; }
        public string? msisdn { get; set; }
        public int? duration { get; set; }
        public DateTime? playDate { get; set; }
        public string? status { get; set; }
        public DateTime? lastpayment { get; set; }
    }
}
