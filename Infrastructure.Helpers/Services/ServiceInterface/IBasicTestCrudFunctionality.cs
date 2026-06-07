using Infrastructure.Helpers.Models.Common;
using Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Services.ServiceInterface
{
    public interface IBasicTestCrudFunctionality
    {
        Task<ApiResponse> GetStaticRules(string pagename);
        Task<ApiResponse> userProfile(string msisdn);
        Task<ApiResponse> UpdateUserProfile(UpdateUserProfileRequestModel updateUserProfile);
        Task<ApiResponse> userScoreForProfilePopUp(string msisdn);
        Task<ApiResponse> userSubVerifByRequestID();
        Task<ApiResponse> SaveLog(string mobno, string campaignKey, string cname, string theme, string srcurl, string userAgent, string queryString, string ip);
    }
}
