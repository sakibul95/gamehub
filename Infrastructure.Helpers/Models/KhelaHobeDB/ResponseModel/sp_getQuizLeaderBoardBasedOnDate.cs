using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.ResponseModel
{
    [Keyless]
    public class sp_getQuizLeaderBoardBasedOnDate
    {
        public string? Name { get; set; }
        public string? Msisdn { get; set; }
        
        public int? Round { get; set; }
        public int? score { get; set; }
        public string? ImageName { get; set; }
    }
}
