using Infrastructure.Helpers.Models.Common;
using Infrastructure.Helpers.Services.ServiceInterface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : ControllerBase
    {
        public readonly IGameFunctionality _iGameFunctionality;
        private readonly IHttpContextAccessor _contextHttp;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;

        public GameController(IGameFunctionality gameFunctionality, IHttpContextAccessor httpContextAccessor,
                                IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
        {
            _iGameFunctionality = gameFunctionality;
            _contextHttp = httpContextAccessor;
            _env = webHostEnvironment;
            _configuration = configuration;
        }


        [HttpGet("getGameLeaderBoardBasedOnDate")]
        public async Task<IActionResult> getGameLeaderBoardBasedOnDate(string? filtereType, string? msisdn)
        {
            try
            {
                var result = await _iGameFunctionality.getGameLeaderBoardBasedOnDate(filtereType, msisdn);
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
        
        //[HttpGet("getGameLeaderBoardBasedOnDateTest")]
        //public async Task<IActionResult> getGameLeaderBoardBasedOnDateTest(string? filtereType, string? msisdn)
        //{
        //    try
        //    {
        //        var result = await _iGameFunctionality.getGameLeaderBoardBasedOnDateTest(filtereType, msisdn);
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new ApiResponse()
        //        {
        //            Status = "Error",
        //            StatusCode = 400,
        //            Message = ex.Message
        //        });
        //    }
        //}

        [HttpPost("UpdateGameResult")]
        public async Task<IActionResult> UpdateGameResult(GameResultModel? gameResultModel)
        {
            try
            {
                var result = await _iGameFunctionality.UpdateGameResult(gameResultModel);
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

        [HttpGet("getWordGuessWords")]
        public async Task<IActionResult> getWordGuessWords()
        {
            try
            {
                var result = await _iGameFunctionality.getWordGuessWords();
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
