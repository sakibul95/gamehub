using Infrastructure.Helpers.DataContext;
using Infrastructure.Helpers.Models.Common;
using Infrastructure.Helpers.Models.KhelaHobeDB.Entity;
using Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel;
using Infrastructure.Helpers.Models.KhelaHobeDB.ResponseModel;
using Infrastructure.Helpers.Models.RoktodanDB;
using Infrastructure.Helpers.Services.ServiceInterface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Services.ServiceImplementation
{
    public class RoktodanService : IRoktodanService
    {
        public readonly RoktodanDBContext _RoktodanDBContext;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _contextHttp;
        public RoktodanService(RoktodanDBContext RoktodanDBContext, IConfiguration configuration, IHttpContextAccessor httpContext)
        {
            _RoktodanDBContext = RoktodanDBContext;
            _configuration = configuration;
            _contextHttp = httpContext;
        }

        public async Task<ApiResponse> SavingRoktodanUserModel(roktodan_userInfo roktodan_userInfoModel)
        {
            var response = new ApiResponse();
            try
            {
                
                if (roktodan_userInfoModel.name != null && roktodan_userInfoModel.name != "")
                {

                    await _RoktodanDBContext.roktodan_userInfo.AddAsync(new roktodan_userInfo
                    {
                         msisdn = roktodan_userInfoModel.msisdn,
                         name = roktodan_userInfoModel.name,
                         accType = roktodan_userInfoModel.accType,
                         address = roktodan_userInfoModel.address,
                         bloodgroup = roktodan_userInfoModel.bloodgroup,
                         district_id = roktodan_userInfoModel.district_id,
                         division_id = roktodan_userInfoModel.division_id,
                         gender = roktodan_userInfoModel.gender,
                         TimeStamp = DateTime.Now,
                         upozila_id = roktodan_userInfoModel.upozila_id,
                         dob = roktodan_userInfoModel.dob,
                         last_blood_donate = roktodan_userInfoModel.last_blood_donate
                    });
                    await _RoktodanDBContext.SaveChangesAsync();

                    response.Status = "Success";
                    response.StatusCode = 200;
                    response.Data = "Data Saved Successfully.";
                    return response;
                } else
                {
                    response.Status = "Not Succeded";
                    response.StatusCode = 200;
                    response.Data = "Name can not be empty.";
                    return response;
                }

                
            }
            catch (Exception ex)
            {
                response.Status = "Not Succeded";
                response.StatusCode = 500;
                response.Data = ex.Message;
                return response;
            }
            return response;
        }
        
        public async Task<ApiResponse> GetUsersBasedOnParams(string? division_id, string? districty_id, string? upozella_id, string? bloodgroup, string acctype)
        {
            var response = new ApiResponse();
            try
            {

                var result = await _RoktodanDBContext.GetUsersBasedOnParamsModel.FromSqlRaw($"call sp_getUsersBasedOnParams(@p_division_id,@p_districty_id,@p_upozella_id,@p_bloodgroup,@p_acctype)", 
                                                                                            new MySqlParameter("p_division_id", division_id),
                                                                                            new MySqlParameter("p_districty_id", districty_id),
                                                                                            new MySqlParameter("p_upozella_id", upozella_id),
                                                                                            new MySqlParameter("p_bloodgroup", bloodgroup),
                                                                                            new MySqlParameter("p_acctype", acctype)).ToListAsync();
                response.Status = "Success";
                response.StatusCode = 200;
                response.Data = result;
                return response;
            }
            catch (Exception ex)
            {
                response.Status = "Not Succeded";
                response.StatusCode = 500;
                response.Data = ex.Message;
                return response;
            }
            return response;
        }
    }
}
