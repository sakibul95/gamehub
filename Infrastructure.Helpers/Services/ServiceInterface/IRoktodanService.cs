using Infrastructure.Helpers.Models.Common;
using Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel;
using Infrastructure.Helpers.Models.RoktodanDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Services.ServiceInterface
{
    public interface IRoktodanService
    {
        Task<ApiResponse> SavingRoktodanUserModel(roktodan_userInfo roktodan_userInfoModel);
        Task<ApiResponse> GetUsersBasedOnParams(string? division_id, string? districty_id, string? upozella_id, string? bloodgroup, string acctype);
    }
}
