using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel
{
    [Keyless]
    public class KhealhobeQuizSubscriptionUpdateRequestModel
    {
        public string? msisdn { get; set; }
        public string? subscriptionReqId { get; set; }
        public int? status { get; set; }
        public string? segment { get; set; }
    }
}
