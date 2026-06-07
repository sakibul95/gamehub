using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel
{
    public class LoginModel
    {
        public string? mobileNo { get; set; }
        public string? pass { get; set; }
        public string? name { get; set; }
        public string? srcUrl { get; set; }
    }
}
