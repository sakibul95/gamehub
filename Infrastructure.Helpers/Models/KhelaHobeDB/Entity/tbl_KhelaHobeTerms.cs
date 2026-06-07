using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public partial class tbl_KhelaHobeTerms
    {
        public long Id { get; set; }
        public int? Serial { get; set; }
        public string? Type { get; set; }
        public string? Message { get; set; }
        public string? MessageEnglish { get; set; }
        public string? title { get; set; }
        public string? pagename { get; set; }
        public DateTime? TimeStamp { get; set; }
    }
}
