using Infrastructure.Helpers.Models.KhelaHobeDB.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.ResponseModel
{
    public class SelectedQuizSelectionModel
    {
        public string IsPlayed { get; set; }
        public int? TimeDuration { get; set; }
        public List<quizQuestionsModel> Qlist { get; set; }
    }
}
