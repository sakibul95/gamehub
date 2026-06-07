using Infrastructure.Helpers.Models.Common;
using Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel;
using Infrastructure.Helpers.Services.ServiceInterface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DefaultController : ControllerBase
    {
        public readonly IBasicTestCrudFunctionality _iBasicTestCrud;
        private readonly IHttpContextAccessor _contextHttp;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;

        public DefaultController(IBasicTestCrudFunctionality basicTestCrud, IHttpContextAccessor httpContextAccessor,
                                IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
        {
            _iBasicTestCrud = basicTestCrud;
            _contextHttp = httpContextAccessor;
            _env = webHostEnvironment;
            _configuration = configuration;
        }

        //[Authorize]
        [HttpGet("GetStaticRules")]
        public async Task<IActionResult> GetStaticRules(string pagename )
        {
            try
            {
                var result = await _iBasicTestCrud.GetStaticRules(pagename);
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

        [HttpGet("SaveLog")]
        public async Task<IActionResult> SaveLog(string? mobno, string? campaignKey, string? cname, string? theme, string? srcurl, string? ip)
        {
            try
            {
                var userAgent = Request.Headers.UserAgent.ToString(); 
                var queryString = Request.QueryString.ToString();
                
                var result = await _iBasicTestCrud.SaveLog(mobno,campaignKey,cname, theme, srcurl, userAgent, queryString, ip);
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

        [HttpGet("userProfile")]
        public async Task<IActionResult> userProfile(string msisdn)
        {
            try
            {
                var result = await _iBasicTestCrud.userProfile(msisdn);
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

        [HttpPost("UpdateUserProfile")]
        public async Task<IActionResult> UpdateUserProfile(UpdateUserProfileRequestModel updateUserProfile)
        {
            try
            {
                var result = await _iBasicTestCrud.UpdateUserProfile(updateUserProfile);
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

        [HttpGet("userScoreForProfilePopUp")]
        public async Task<IActionResult> userScoreForProfilePopUp(string msisdn)
        {
            try
            {
                var result = await _iBasicTestCrud.userScoreForProfilePopUp(msisdn);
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

        [HttpGet("userSubVerifByRequestID")]
        public async Task<IActionResult> userSubVerifByRequestID()
        {
            try
            {
                var result = await _iBasicTestCrud.userSubVerifByRequestID();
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
