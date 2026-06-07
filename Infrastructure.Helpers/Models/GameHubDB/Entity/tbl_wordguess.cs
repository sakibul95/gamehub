using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity
{
    public class tbl_wordguess
    {
        public long id { get; set; }
        public string word { get; set; }
        public string? category { get; set; }
        public string? clue { get; set; }
    }
}
