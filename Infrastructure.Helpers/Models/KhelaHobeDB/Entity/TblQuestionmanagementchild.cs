using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public class TblQuestionmanagementchild
    {
        public int Id { get; set; }
        public string LiveQuizId { get; set; }
        public string QuestionManagementParentId { get; set; }
        public DateTime? TimeStamp { get; set; }
        public int? Slno { get; set; }
    }
}
