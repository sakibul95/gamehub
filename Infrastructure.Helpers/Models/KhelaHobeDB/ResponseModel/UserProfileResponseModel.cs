using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.ResponseModel
{
    public class UserProfileResponseModel
    {
        public string? msisdn { get; set; }
        public string? name { get; set; }
        public string? imageName { get; set; }
        public string? dailyQuizPoints { get; set; }
        public string? monthlyQuizPoints { get; set; }
        public string? dailyGamePoints { get; set; }
        public string? monthlyGamePoints { get; set; }
        public string? previousPaymentDate { get; set; }
        public string? nextPaymentDate { get; set; }
        public int? quizRoundPlayed { get; set; }
        public int? status { get; set; }
    }
}
