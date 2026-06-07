using Infrastructure.Helpers.Models.Common;
using Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel;
using Infrastructure.Helpers.Services.ServiceInterface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuizController : ControllerBase
    {

        public readonly IQuizFunctionality _iQuizFunctionality;
        private readonly IHttpContextAccessor _contextHttp;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;

        public QuizController(IQuizFunctionality QuizFunctionality, IHttpContextAccessor httpContextAccessor,
                                IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
        {
            _iQuizFunctionality = QuizFunctionality;
            _contextHttp = httpContextAccessor;
            _env = webHostEnvironment;
            _configuration = configuration;
        }

        [HttpGet("GetQuizCategories")]
        public async Task<IActionResult> GetQuizCategories()
        {
            try
            {
                var result = await _iQuizFunctionality.GetQuizCategories();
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

        [HttpGet("GetKhelaHobeBanners")]
        public async Task<IActionResult> GetKhelaHobeBanners(string type, string pageName)
        {
            try
            {
                var result = await _iQuizFunctionality.GetKhelaHobeBanners(type,pageName);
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

        //[HttpPost("SavingQuizQuestion")]
        //public async Task<IActionResult> SavingQuizQuestion(QuizQuestionsSavingRequestModel quizQuestionsSavingRequestModel)
        //{
        //    try
        //    {
        //        var result = await _iQuizFunctionality.SavingQuizQuestion(quizQuestionsSavingRequestModel);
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

        //[HttpPost("GetRandomOrCatQuiz")]
        //public async Task<IActionResult> GetRandomOrCatQuiz([FromBody] QuesSelectionModel? quesSelectionModel)
        //{
        //    try
        //    {
        //        var result = await _iQuizFunctionality.GetRandomOrCatQuiz(quesSelectionModel);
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

        //[HttpPost("SaveQuizAnswer")]
        //public async Task<IActionResult> SaveQuizAnswer([FromBody] QuizAnswerModel quizAnswerModel)
        //{
        //    try
        //    {
        //        var result = await _iQuizFunctionality.SaveQuizAnswer(quizAnswerModel);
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

        //  [HttpPost("SaveQuizAnswer_special")]
        //public async Task<IActionResult> SaveQuizAnswer_special([FromBody] QuizAnswerModel quizAnswerModel)
        //{
        //    try
        //    {
        //        var result = await _iQuizFunctionality.SaveQuizAnswer_special(quizAnswerModel);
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


        [HttpGet("UserProfileInfo")]
        public async Task<IActionResult> UserProfileInfo(string msisdn)
        {
            try
            {
                var result = await _iQuizFunctionality.UserProfileInfo(msisdn);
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
        [HttpGet("KhelahobeQuizSubscriptionCheckWithBkashSubs")]
        public async Task<IActionResult> KhelahobeQuizSubscriptionCheckWithBkashSubs(string msisdn, string? campaign_url, string? segment)
        {
            try
            {
                var result = await _iQuizFunctionality.KhelahobeQuizSubscriptionCheckWithBkashSubs(msisdn, campaign_url, segment);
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

[HttpGet("KhelahobeQuizSubscriptionCheckWithBkashSubsCampaign")]
        public async Task<IActionResult> KhelahobeQuizSubscriptionCheckWithBkashSubsCampaign(string msisdn, string? campaign_url, string? segment)
        {
            try
            {
                var result = await _iQuizFunctionality.KhelahobeQuizSubscriptionCheckWithBkashSubsCampaign(msisdn, campaign_url, segment);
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


        //[HttpGet("UpdateQuizAnswerSummaryByMsisdn")]
        //public async Task<IActionResult> UpdateQuizAnswerSummaryByMsisdn(string msisdn)
        //{
        //    try
        //    {
        //        var result = await _iQuizFunctionality.UpdateQuizAnswerSummaryByMsisdn(msisdn);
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

        [HttpGet("getQuizLeaderBoardBasedOnDate")]
        public async Task<IActionResult> getQuizLeaderBoardBasedOnDate(string? filtereType, string? msisdn)
        {
            try
            {
                var result = await _iQuizFunctionality.getQuizLeaderBoardBasedOnDate(filtereType, msisdn);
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

 [HttpGet("getQuizLeaderBoardBasedOnDate_special")]
        public async Task<IActionResult> getQuizLeaderBoardBasedOnDate_special(string? filtereType, string? msisdn)
        {
            try
            {
                var result = await _iQuizFunctionality.getQuizLeaderBoardBasedOnDate_special(filtereType, msisdn);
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


        [HttpGet("getWinnerListBasedOnQuizOrGame")]
        public async Task<IActionResult> getWinnerListBasedOnQuizOrGame(string? filtereType, string? msisdn)
        {
            try
            {
                var result = await _iQuizFunctionality.getWinnerListBasedOnQuizOrGame(filtereType, msisdn);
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

        [HttpGet("KhelahobeCancelSubscription")]
        public async Task<IActionResult> CancelSubscription(string msisdn, string segment)
        {
            try
            {
                var result = await _iQuizFunctionality.CancelSubscription(msisdn ,segment);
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

        [HttpPost("KhealhobeQuizSubscriptionUpdate")]
        public async Task<IActionResult> KhealhobeQuizSubscriptionUpdate(KhealhobeQuizSubscriptionUpdateRequestModel reqModel)
        {
            try
            {
                var result = await _iQuizFunctionality.KhealhobeQuizSubscriptionUpdate(reqModel.msisdn, reqModel.subscriptionReqId, reqModel.status, reqModel.segment);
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

        [HttpGet("KhelahobeQuizOnlySubscriptionCheck")]
        public async Task<IActionResult> KhelahobeQuizOnlySubscriptionCheck(string msisdn, string segment)
        {
            try
            {
                var result = await _iQuizFunctionality.KhelahobeQuizOnlySubscriptionCheck(msisdn, segment);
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

        //[HttpGet("KhelahobeQuizResultCheck")]
        //public async Task<IActionResult> KhelahobeQuizResultCheck(string msisdn)
        //{
        //    try
        //    {
        //        var result = await _iQuizFunctionality.KhelahobeQuizResultCheck(msisdn);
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

    }
}
