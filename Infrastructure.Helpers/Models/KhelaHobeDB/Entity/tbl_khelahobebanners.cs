using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public class tbl_khelahobebanners
    {
        public long Id { get; set; }
        public string? ImageName { get; set; }
        public DateTime? TimeStamp { get; set; }
        public string? ImageUrl { get; set; }
        public string? Type { get; set; }
        public string? PageName { get; set; }
    }
}
