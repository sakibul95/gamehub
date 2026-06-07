using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel
{
    public class QuesSelectionModel
    {
        public string? fbid { get; set; }
        public int? isRandom { get; set; }
        //public List<QuizCatModel> quizCats { get; set; }
        public string[]? quizCats { get; set; }

        public string? ServiceName { get; set; }
    }

}
