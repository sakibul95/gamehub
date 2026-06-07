using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.ResponseModel
{
    [Keyless]
    public class sp_getCricketDoodleGameLeaderBoardBasedOnDate
    {
        public string? Name { get; set; }
        public string? msisdn { get; set; }
        public string? duration { get; set; }
        public string? score { get; set; }
        public string? imageName { get; set; }
    }
}
