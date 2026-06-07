using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.ResponseModel
{
    public class BkashSubscriptionResponseModel
    {
        public string? subscriptionRequestId { get; set; }
        public string? redirectURL { get; set; }
        public DateTime? expirationTime { get; set; }
        public DateTime? timeStamp { get; set; }
        public string? status { get; set; }
        public List<FailedReason>? reason { get; set; }
        public string? errorCode { get; set; }
    }
    public class FailedReason
    {
        public string? field { get; set; }
        public string? message { get; set; }
        public int? rejectedValue { get; set; }
    }
}
