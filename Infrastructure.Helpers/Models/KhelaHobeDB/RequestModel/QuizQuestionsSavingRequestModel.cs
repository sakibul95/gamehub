using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel
{
    public class QuizQuestionsSavingRequestModel
    {
        public string? Question { get; set; }
        public string? Option1 { get; set; }
        public string? Option2 { get; set; }
        public string? Option3 { get; set; }
        public string? Answer { get; set; }
        public string? QuestionCategory { get; set; }
        public string? QuestionImage { get; set; }
    }
}
