using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public class tbl_quizanswersummary
    {
        public int Id { get; set; }
        public string? Msisdn { get; set; }
        public int? rightAns { get; set; }
        public DateTime? TimeStamp {get;set;}
        public int? TimeTaken { get; set; }
        public int? Round { get; set; }
        public int? TotalQues { get; set; }
        public string? ServiceName { get; set; }
        public string? status { get; set; }
        public DateTime? lastpaymnet { get; set; }
    }
}
