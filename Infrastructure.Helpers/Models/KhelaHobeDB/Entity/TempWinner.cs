using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    [Keyless]
    public  class TempWinner
    {
        public string Name { get; set; }
        public string Fbid { get; set; }
        public int? Round { get; set; }
        public int? Time { get; set; }
        public int? RightAns { get; set; }
        public string ImageName { get; set; }
    }
}
