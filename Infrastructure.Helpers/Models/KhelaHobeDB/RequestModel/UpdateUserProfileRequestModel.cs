using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel
{
    public class UpdateUserProfileRequestModel
    {
        public string? Name { get; set; }
        public string? ImageName { get; set; }
        public string? Msisdn { get; set; }
    }
}
