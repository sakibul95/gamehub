using Infrastructure.Helpers.Models.Common;
using Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel;
using Infrastructure.Helpers.Models.RoktodanDB;
using Infrastructure.Helpers.Services.ServiceInterface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoktodanController : ControllerBase
    {
        public readonly IRoktodanService _iRoktodanService;
        private readonly IHttpContextAccessor _contextHttp;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;

        public RoktodanController(IRoktodanService RoktodanService, IHttpContextAccessor httpContextAccessor,
                                IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
        {
            _iRoktodanService = RoktodanService;
            _contextHttp = httpContextAccessor;
            _env = webHostEnvironment;
            _configuration = configuration;
        }

        [HttpPost("SavingRoktodanUserModel")]
        public async Task<IActionResult> SavingRoktodanUserModel(roktodan_userInfo roktodan_userInfoModel)
        {
            try
            {
                var result = await _iRoktodanService.SavingRoktodanUserModel(roktodan_userInfoModel);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse()
                {
                    Status = "Error",
                    StatusCode = 400,
                    Message = ex.Message
                });
            }
        }

        [HttpGet("GetUsersBasedOnParams")]
        public async Task<IActionResult> GetUsersBasedOnParams(string? division_id, string? districty_id, string? upozella_id, string? bloodgroup, string acctype)
        {
            try
            {
                var result = await _iRoktodanService.GetUsersBasedOnParams(division_id, districty_id, upozella_id, bloodgroup, acctype);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse()
                {
                    Status = "Error",
                    StatusCode = 400,
                    Message = ex.Message
                });
            }
        }
    }
}
