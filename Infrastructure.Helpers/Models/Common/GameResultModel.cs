using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.Common
{
    public class GameResultModel
    {
        public string? Score1 { get; set; }
        public string? Score2 { get; set; }
        public string? Score3 { get; set; }
        public string? Score4 { get; set; }
        public string? gameName { get; set; }
        public string? msisdn { get; set; }
        public int? duration { get; set; }
    }
}
