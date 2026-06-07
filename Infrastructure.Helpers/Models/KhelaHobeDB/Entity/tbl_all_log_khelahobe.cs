using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.KhelaHobeDB.Entity
{
    public class tbl_all_log_khelahobe
    {
        public int Id { get; set; }
        public string? SOURCE_URL { get; set; }
        public string? SERVICE_REQUEST { get; set; }
        public string? MSISDN { get; set; }
        public string? UAPROFILE_URL { get; set; }
        public string? HS_MANUFACTURER { get; set; }
        public string? HS_MODEL { get; set; }
        public string? HS_DIM { get; set; }
        public string? OS { get; set; }
        public string? Device_IP { get; set; }
        public string? APN { get; set; }
        public string? PORTAL_FULLnSHORT { get; set; }
        public string? Theme_id { get; set; }
        public DateTime? TIME_STAMP { get; set; }
        public string? ckey { get; set; }
        public string? camName { get; set; }
    }
}
