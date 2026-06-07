using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public class TblQuestioncategory
    {
        public string Id { get; set; }
        public string? category { get; set; }
        public DateTime? TimeStamp { get; set; }
        public string? category_eng { get; set; }
        public string? imageUrl { get; set; }
    }
}
