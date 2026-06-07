using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.ResponseModel
{
    [Keyless]
    public class QuizQuestionsModel
    {
        public double? Id { get; set; }
        public string? Question { get; set; }
        public string? Option1 { get; set; }
        public string? Option2 { get; set; }
        public string? Option3 { get; set; }
        public string? Answer { get; set; }
        public double? LEVEL { get; set; }
        public string? Theme { get; set; }
        public DateTime? TimeStamp { get; set; }
        public string? UploadBy { get; set; }
        public string? QuestionCategory { get; set; }
        public string? QuestionImage { get; set; }
        public string? category { get; set; }
    }
}
