using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel
{
    public class QuizAnswerModel
    {
        public string? msisdn { get; set; }
        public string? qid { get; set; }
        public string? answer { get; set; }
        public string? timetaken { get; set; }
        public string? ServiceName { get; set; }
    }
}
