using Infrastructure.Helpers.DataContext;
using Infrastructure.Helpers.Models.Common;
using Infrastructure.Helpers.Models.KhelaHobeDB.Entity;
using Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IHttpContextAccessor _contextHttp;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly KhelaHobeDBContext _khelaHobeDBContext;
        public UserController(IHttpContextAccessor httpContextAccessor,
                              IWebHostEnvironment webHost,
                              IConfiguration configuration,
                              KhelaHobeDBContext khelaHobeDBContext)
        {
            _contextHttp = httpContextAccessor;
            _env = webHost;
            _configuration = configuration;
            _khelaHobeDBContext = khelaHobeDBContext;
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync(LoginModel model)
        {
            var user = await UserAuthenticated(model.srcUrl, model.mobileNo);
            if (user?.Msisdn != null)
            {
                var token = await GenerateJwtToken(model.mobileNo);
                var response = new ApiResponse();
                response.Status = "Success";
                response.StatusCode = 200;
                response.Data = new {
                    user = user,
                    token = token,
                    isAuthenticated = true
                };
                return Ok(response);
            }

            return Unauthorized();
        }

        private async Task<tbl_KhelaHobeUserInfo> UserAuthenticated(string? srcUrl, string? mobileNo)
        {
            var ckey = srcUrl.ToLower().Contains("ckey=") != false ?
                   srcUrl.ToLower().Split("ckey=")[1] :
                   null;

            if (mobileNo!= null )
            {
                var user = await _khelaHobeDBContext.tbl_khelahobeuserinfo.Where(x => x.Msisdn == mobileNo).FirstOrDefaultAsync();

                if (user == null)
                {
                    await _khelaHobeDBContext.AddAsync(new tbl_KhelaHobeUserInfo
                    {
                        Msisdn = mobileNo,
                        Name = "User",
                        ImageName = "https://crm.khelaahobe.com/static/avaters/avatar1.webp",
                        SourceUrl = srcUrl,
                        Ckey = (ckey == null || ckey == "" ? null : ckey),
                        TimeStamp = DateTime.Now,
                    });
                    await _khelaHobeDBContext.SaveChangesAsync();

                    var userInfo = await _khelaHobeDBContext.tbl_khelahobeuserinfo.Where(x => x.Msisdn == mobileNo).FirstOrDefaultAsync();
                    
                    return userInfo;
                }

                return user;
            }
            return new tbl_KhelaHobeUserInfo();
        }

        private async Task<string> GenerateJwtToken(string mobileNo)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetSection("JwtSecurityToken:Key").Value));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(_configuration.GetSection("JwtSecurityToken:Issuer").Value, _configuration.GetSection("JwtSecurityToken:Audience").Value, new[]
            {
                new Claim("MobileNo", mobileNo)
            }, expires: DateTime.Now.AddMinutes(30), signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
}
