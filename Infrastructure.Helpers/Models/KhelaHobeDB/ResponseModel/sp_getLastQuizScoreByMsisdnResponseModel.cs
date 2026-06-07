using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.ResponseModel
{
    [Keyless]
    public class sp_getLastQuizScoreByMsisdnResponseModel
    {
        public long? score { get; set; } 
    }
}
