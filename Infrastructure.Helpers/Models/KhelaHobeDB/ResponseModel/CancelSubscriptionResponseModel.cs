using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.ResponseModel
{
    public class CancelSubscriptionResponseModel
    {
        public int? subscriptionId { get; set; }
        public string? subscriptionStatus { get; set; }
        public object? message { get; set; }
        public DateTime? instant { get; set; }
        #region ErorrFields
        public DateTime? timestamp { get; set; }
        public int? status { get; set; }
        public string? error { get; set; }
        public string? path { get; set; }
        #endregion
    }
}
