using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    [Keyless]
    public class tbl_tempSubReqStatus
    {
        public string SubscriptionRequestId { get; set; }
        public int Status { get; set; }
    }
}
