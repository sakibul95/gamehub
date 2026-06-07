using Infrastructure.Helpers.DataContext;
using Infrastructure.Helpers.Models.Common;
using Infrastructure.Helpers.Models.GameHubDB.Entity;
//using Infrastructure.Helpers.Models.KhelaHobeDB.Entity;
//using Infrastructure.Helpers.Models.GameHubDB.RequestModel;
//using Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel;
//using Infrastructure.Helpers.Models.KhelaHobeDB.ResponseModel;
using Infrastructure.Helpers.Models.GameHubDB.ResponseModel;
using Infrastructure.Helpers.Models.KhelaHobeDB.Entity;
using Infrastructure.Helpers.Services.ServiceInterface;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Services.ServiceImplementation
{
    public class QuizFunctionalityService : IQuizFunctionality
    {
        public readonly ApplicationDbContext _applicationDbContext;
        public readonly KhelaHobeDBContext _KhelaHobeDBContext;
        public readonly GameHubDbContext _GameHubDbContext;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _contextHttp;
        public QuizFunctionalityService(ApplicationDbContext applicationDbContext, KhelaHobeDBContext KhelaHobeDBContext, IConfiguration configuration, IHttpContextAccessor httpContext, GameHubDbContext gameHubDbContext)
        {
            _applicationDbContext = applicationDbContext;
            _KhelaHobeDBContext = KhelaHobeDBContext;
            _configuration = configuration;
            _contextHttp = httpContext;
            _GameHubDbContext = gameHubDbContext;
        }

        public async Task<ApiResponse> GetQuizCategories()
        {
            var response = new ApiResponse();
            try
            {
                var result = await _KhelaHobeDBContext.tbl_questioncategory.ToListAsync();
                if (result.Count > 0)
                {
                    response.StatusCode = 200;
                    response.Status = "Success";
                    response.Data = result;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Data = ex.StackTrace;
                return response;
            }
            return response;
        }
        public async Task<ApiResponse> GetKhelaHobeBanners(string type, string pageName)
        {
            var response = new ApiResponse();
            try
            {
                var result = await _KhelaHobeDBContext.tbl_khelahobebanners.Where(x => x.Type == type && x.PageName == pageName).ToListAsync();
                if (result.Count > 0)
                {
                    response.StatusCode = 200;
                    response.Status = "Success";
                    response.Data = result;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Data = ex.StackTrace;
                return response;
            }
            return response;
        }

        //public async Task<ApiResponse> SavingQuizQuestion(QuizQuestionsSavingRequestModel quizQuestionsSavingRequestModel)
        //{
        //    var response = new ApiResponse();
        //    try
        //    {
        //        if (quizQuestionsSavingRequestModel != null)
        //        {
        //            await _KhelaHobeDBContext.tbl_quizquestions.AddAsync(new tbl_quizQuestions
        //            {
        //                 Question = quizQuestionsSavingRequestModel.Question,
        //                 Answer = quizQuestionsSavingRequestModel.Answer,
        //                 Option1 = quizQuestionsSavingRequestModel.Option1,
        //                 Option2 = quizQuestionsSavingRequestModel.Option2,
        //                 Option3 = quizQuestionsSavingRequestModel.Option3,
        //                 QuestionCategory = quizQuestionsSavingRequestModel.QuestionCategory,
        //                 QuestionImage = quizQuestionsSavingRequestModel.QuestionImage,
        //                 TimeStamp = DateTime.Now
        //            });
        //            await _KhelaHobeDBContext.SaveChangesAsync();

        //            response.Status = "Success";
        //            response.StatusCode= 200;
        //            response.Data = "Data Saved Successfully.";
        //            return response;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Message = ex.Message;
        //        response.Data = ex.StackTrace;
        //        return response;
        //    }
        //    return response;
        //}
        //public async Task<ApiResponse> GetRandomOrCatQuiz(QuesSelectionModel quesSelectionModel)
        //{
        //    var response = new ApiResponse();
        //    try
        //    {
        //        if (quesSelectionModel != null)
        //        {
        //            var selectedQuizSelectionModel = new SelectedQuizSelectionModel();

        //            var playQount = await _KhelaHobeDBContext.tbl_quizplaycount.Where(x => x.Msisdn == quesSelectionModel.fbid && x.TimeStamp.Value.Date == DateTime.UtcNow.AddHours(6).Date && x.ServiceName == quesSelectionModel.ServiceName).FirstOrDefaultAsync();
                    
        //            if (playQount == null)
        //            {
        //                await _KhelaHobeDBContext.tbl_quizplaycount.AddAsync(new tbl_QuizPlayCount
        //                {
        //                    Msisdn = quesSelectionModel.fbid,
        //                    Count = 1,
        //                    //TimeStamp = DateTime.UtcNow.AddHours(6),
        //                    TimeStamp = DateTime.Now,
        //                    ServiceName = quesSelectionModel.ServiceName
        //                });

        //                await _KhelaHobeDBContext.SaveChangesAsync();

        //                selectedQuizSelectionModel.IsPlayed = "0";
        //            }
        //            else if (playQount.Count <= 2)
        //            {
        //                playQount.Count += 1;
        //                await _KhelaHobeDBContext.SaveChangesAsync();

        //                selectedQuizSelectionModel.IsPlayed = "0";
        //            }
        //            else
        //            {
        //                selectedQuizSelectionModel.IsPlayed = "1";

        //                response.Status = "Success";
        //                response.StatusCode = 200;
        //                response.Data = selectedQuizSelectionModel;
        //                return response;
        //            }


        //            if (selectedQuizSelectionModel.IsPlayed != "1" && selectedQuizSelectionModel.IsPlayed != null)
        //            {
        //                if (quesSelectionModel.isRandom == 1)
        //                {

        //                    var result = await _KhelaHobeDBContext.quizQuestionsModels.FromSqlRaw($"call sp_getRandomizeQuestions(@quesCount)", new MySqlParameter("quesCount", 40)).ToListAsync();
        //                    selectedQuizSelectionModel.Qlist = result;
        //                    selectedQuizSelectionModel.TimeDuration = 100;
        //                    response.Status = "Success";
        //                    response.StatusCode = 200;
        //                    response.Data = selectedQuizSelectionModel;
        //                    return response;

        //                }
        //                else
        //                {
        //                    //var category = quesSelectionModel.quizCats.Split(',');
        //                    var cat1 = quesSelectionModel.quizCats.Length > 0 ? quesSelectionModel.quizCats[0] : null;
        //                    var cat2 = quesSelectionModel.quizCats.Length > 1 ? quesSelectionModel.quizCats[1] : null;
        //                    var cat3 = quesSelectionModel.quizCats.Length > 2 ? quesSelectionModel.quizCats[2] : null;

        //                    var result = await _KhelaHobeDBContext.quizQuestionsModels
        //                                                          .FromSqlRaw("call sp_getCatWiseQuestions({0}, {1}, {2}, {3})", 40, cat1, cat2, cat3)
        //                                                          .ToListAsync();

        //                    selectedQuizSelectionModel.Qlist = result;
        //                    selectedQuizSelectionModel.TimeDuration = 100;
        //                    response.Status = "Success";
        //                    response.StatusCode = 200;
        //                    response.Data = selectedQuizSelectionModel;
        //                    return response;

        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return response;
        //}
    //    public async Task<ApiResponse> SaveQuizAnswer(QuizAnswerModel quizAnswerModel)
    //    {
    //        var response = new ApiResponse();
    //        var headerReferer = _contextHttp.HttpContext.Request.Headers["Referer"].ToString();
    //        if (headerReferer.Contains("http://localhost:5173") || headerReferer.Contains("khelaahobe.com") || headerReferer.Contains("localhost:5280") || headerReferer.Contains("stg.khelaahobe.com"))
    //        {
    //            try
    //            {
    //                var qcheck = await _KhelaHobeDBContext.tbl_quizquestions.Where(x => x.Id.ToString() == quizAnswerModel.qid && x.Answer.ToLower() == quizAnswerModel.answer.ToLower()).FirstOrDefaultAsync();
    //                int isRight = 0;
    //                if (qcheck != null)
    //                {
    //                    isRight = 1;
    //                }

    //                Int64 Intqid = Convert.ToInt64(quizAnswerModel.qid);
    //                int? round = null;
    //                if (quizAnswerModel.msisdn != null)
    //                {
    //                    var r = await _KhelaHobeDBContext.tbl_quizplaycount.Where(i => i.Msisdn == quizAnswerModel.msisdn
    //                                                                             //&& i.TimeStamp.Value.Date == DateTime.UtcNow.AddHours(6).Date
    //                                                                             && i.TimeStamp.Value.Date == DateTime.Now.Date && i.ServiceName == "regularQuiz"
    //                                                                             ).Select(x => x.Count).FirstOrDefaultAsync();

    //                    //var currentDate = DateTime.Now.Date;

    //                    //var r = await _KhelaHobeDBContext.tbl_quizplaycount
    //                    //    .Where(i => i.Msisdn == quizAnswerModel.msisdn &&
    //                    //                i.TimeStamp.HasValue)
    //                    //    .Select(x => new
    //                    //    {
    //                    //        x.Count,
    //                    //        Date = x.TimeStamp.Value.Date
    //                    //    })
    //                    //    .ToListAsync();

    //                    //var result = r.FirstOrDefault(x => x.Date == currentDate)?.Count;

    //                    //round = (int)result;
    //                    round = (int)r;

    //                }

    //                var quizcount = await _KhelaHobeDBContext.tbl_quizanswer.Where(x => x.Msisdn == quizAnswerModel.msisdn
    //                                                                                    && x.TimeStamp.Value.Date == DateTime.Now.Date
    //                                                                                    && x.Round == round).CountAsync();

    //                var userSubscription = await _KhelaHobeDBContext.tbl_khelahobequizsubscription.Where(x => x.Msisdn == quizAnswerModel.msisdn && x.serviceType != "special").OrderByDescending(x => x.LastChargeDate).FirstOrDefaultAsync();
    //                string status;
    //                DateTime today = DateTime.Today;


    //                if (userSubscription?.LastChargeDate != null)
    //                {
    //                    DateTime lastPayment = userSubscription.LastChargeDate.Value.Date;
    //                    status = (today.Subtract(lastPayment).TotalDays > 7) ? "inactive" : "active";
    //                }
    //                else
    //                {
    //                    status = "inactive";
    //                }


    //                if (quizcount < 40)
    //                {

    //                    await _KhelaHobeDBContext.tbl_quizanswer.AddAsync(new tbl_QuizAnswer()
    //                    {
    //                        Answer = quizAnswerModel.answer,
    //                        Msisdn = quizAnswerModel.msisdn,
    //                        IsRight = isRight,
    //                        QId = Convert.ToInt64(quizAnswerModel.qid),
    //                        TimeTaken = Convert.ToInt32(quizAnswerModel.timetaken),
    //                        //TimeStamp = DateTime.Now.AddHours(6),
    //                        TimeStamp = DateTime.Now,
    //                        Round = round,
    //                        ServiceName = "khelaHobeQuiz",
    //                        status = status,
    //                        lastpaymnet = userSubscription.LastChargeDate
    //                    });
    //                    await _KhelaHobeDBContext.SaveChangesAsync();

    //                }
    //                response.Status = "Success";
    //                response.StatusCode = 200;
    //                response.Data = "Data Saved Successfully.";
    //                return response;
    //            }
    //            catch (Exception ex)
    //            {
    //                response.Status = "Error";
    //response.StatusCode = 500;
    //response.Data = $"Internal Error: {ex.Message}";
    //            }
    //        }
    //        return response;
    //    }
       
        //public async Task<ApiResponse> SaveQuizAnswer_special(QuizAnswerModel quizAnswerModel)
        //{
        //    var response = new ApiResponse();
        //    var headerReferer = _contextHttp.HttpContext.Request.Headers["Referer"].ToString();
        //    if (headerReferer.Contains("http://localhost:5173/") || headerReferer.Contains("khelaahobe.com") || headerReferer.Contains("localhost:5280") || headerReferer.Contains("stg.khelaahobe.com"))
        //    {
        //        try
        //        {
        //            var qcheck = await _KhelaHobeDBContext.tbl_quizquestions.Where(x => x.Id.ToString() == quizAnswerModel.qid && x.Answer.ToLower() == quizAnswerModel.answer.ToLower()).FirstOrDefaultAsync();
        //            int isRight = 0;
        //            if (qcheck != null)
        //            {
        //                isRight = 1;
        //            }

        //            Int64 Intqid = Convert.ToInt64(quizAnswerModel.qid);
        //            int? round = null;
        //            if (quizAnswerModel.msisdn != null)
        //            {
        //                var r = await _KhelaHobeDBContext.tbl_quizplaycount.Where(i => i.Msisdn == quizAnswerModel.msisdn
        //                                                                         //&& i.TimeStamp.Value.Date == DateTime.UtcNow.AddHours(6).Date
        //                                                                         && i.TimeStamp.Value.Date == DateTime.Now.Date && i.ServiceName == "SpecialQuiz"
        //                                                                         ).Select(x => x.Count).FirstOrDefaultAsync();

                
        //                round = (int)r;

        //            }

        //            var quizcount = await _KhelaHobeDBContext.tbl_quizanswer_special.Where(x => x.Msisdn == quizAnswerModel.msisdn
        //                                                                                && x.TimeStamp.Value.Date == DateTime.Now.Date
        //                                                                                && x.Round == round).CountAsync();

        //            var userSubscription = await _KhelaHobeDBContext.tbl_khelahobequizsubscription.Where(x => x.Msisdn == quizAnswerModel.msisdn && x.serviceType == "special").OrderByDescending(x => x.LastChargeDate).FirstOrDefaultAsync();
        //            string status;
        //            DateTime today = DateTime.Today;
                   

        //            if (userSubscription?.LastChargeDate != null)
        //            {
        //                DateTime lastPayment = userSubscription.LastChargeDate.Value.Date;
        //                status = (today.Subtract(lastPayment).TotalDays > 7) ? "inactive" : "active";
        //            }
        //            else
        //            {
        //                status = "inactive";
        //            }


        //            if (quizcount < 40)
        //            {

        //                await _KhelaHobeDBContext.tbl_quizanswer_special.AddAsync(new tbl_QuizAnswer_Special()
        //                {
        //                    Answer = quizAnswerModel.answer,
        //                    Msisdn = quizAnswerModel.msisdn,
        //                    IsRight = isRight,
        //                    QId = Convert.ToInt64(quizAnswerModel.qid),
        //                    TimeTaken = Convert.ToInt32(quizAnswerModel.timetaken),
        //                    //TimeStamp = DateTime.Now.AddHours(6),
        //                    TimeStamp = DateTime.Now,
        //                    Round = round,
        //                    ServiceName = "specialQuiz",
        //                    status = status,
        //                    lastpaymnet = userSubscription.LastChargeDate
        //                });
        //                await _KhelaHobeDBContext.SaveChangesAsync();

        //            }
        //            response.Status = "Success";
        //            response.StatusCode = 200;
        //            response.Data = "Data Saved Successfully.";
        //            return response;
        //        }
        //        catch (Exception ex)
        //        {
        //        }
        //    }
        //    return response;
        //}
       
        public async Task<ApiResponse> UserProfileInfo(string msisdn)
        {
            var response = new ApiResponse();
            if (msisdn != null && msisdn != "")
            {
                var user = await _GameHubDbContext.TblKhelahobeuserinfos.Where(x => x.Msisdn == msisdn).FirstOrDefaultAsync();
                response.Status = "Success";
                response.StatusCode = 200;
                response.Data = new
                {
                    points = user.Points,
                    name = user.Name,
                    ProfileImage = user.ImageName,
                    msisdn = user.Msisdn
                };
                return response;
            }
            return response;
        }

        public async Task<ApiResponse> KhelahobeQuizSubscriptionCheckWithBkashSubs(string msisdn, string campaign_url, string segment)
        {
            var response = new ApiResponse();
            if (msisdn != null && msisdn != "")
            {
                try
                {


                    //var user = await _KhelaHobeDBContext.tbl_khelahobequizsubscription.Where(x => x.Msisdn == msisdn).OrderByDescending(X => X.TimeStamp).FirstOrDefaultAsync();
                   
                   var user = await _GameHubDbContext.TblKhelahobequizsubscriptions
                    .Where(x => x.Msisdn == msisdn && (segment == "special" ? x.ServiceType == "special" : x.ServiceType != "special") && x.DeactivationDate == null && x.RegStatus == 1)
                    .OrderByDescending(x => x.TimeStamp)
                    .FirstOrDefaultAsync();


                    if (user != null)
                    {
                        response.Data = new
                        {
                            isSubscribed = true,
                        };
                    }
                    else
                    {
                            var res = await CreateSubscription(msisdn, campaign_url, segment);
                            var sres = await KhealhobeQuizSubscriptionUpdate(msisdn, res.subscriptionRequestId, 0, segment);
                            response.Data = new
                            {
                                isSubscribed = false,
                                data = res,
                            };
}


                    // if (user != null)
                    // {
                    //     if (user.DeactivationDate == null && user.RegStatus == 1)
                    //     {
                    //         response.Data = new
                    //         {
                    //             isSubscribed = true,
                    //         };
                    //     }
                    //     else
                    //     {
                    //         var res = await CreateSubscription(msisdn, campaign_url, segment);
                    //         var sres = await KhealhobeQuizSubscriptionUpdate(msisdn, res.subscriptionRequestId, 0);
                    //         response.Data = new
                    //         {
                    //             isSubscribed = false,
                    //             data = res,
                    //         };
                    //     }
                    // }
                    // else
                    // {
                    //     var res = await CreateSubscription(msisdn, campaign_url, segment);
                    //     var sres = await KhealhobeQuizSubscriptionUpdate(msisdn, res.subscriptionRequestId, 0);
                    //     response.Data = new
                    //     {
                    //         isSubscribed = false,
                    //         data = res,
                    //     };
                    // }
                    response.Status = "Success";
                    response.StatusCode = 200;

                    return response;
                }
                catch (Exception ex)
                {
                }
            }
            return response;
        }
        public async Task<ApiResponse> KhelahobeQuizSubscriptionCheckWithBkashSubsCampaign(string msisdn, string campaign_url, string segment)
        {
            var response = new ApiResponse();
            if (msisdn != null && msisdn != "")
            {
                try
                {


                   
                   var user = await _GameHubDbContext.TblKhelahobequizsubscriptions
                    .Where(x => x.Msisdn == msisdn && (segment == "special" ? x.ServiceType == "special" : x.ServiceType != "special") && x.DeactivationDate == null && x.RegStatus == 1)
                    .OrderByDescending(x => x.TimeStamp)
                    .FirstOrDefaultAsync();


                    if (user != null)
                    {
                        response.Data = new
                        {
                            isSubscribed = true,
                        };
                    }
                    else
                    {
                            var res = await CreateSubscriptionCampaign(msisdn, campaign_url, segment);
                            var sres = await KhealhobeQuizSubscriptionUpdate(msisdn, res.subscriptionRequestId, 0, segment);
                            response.Data = new
                            {
                                isSubscribed = false,
                                data = res,
                            };
}


                    response.Status = "Success";
                    response.StatusCode = 200;

                    return response;
                }
                catch (Exception ex)
                {
                }
            }
            return response;
        }

        public async Task<bool> KhealhobeQuizSubscriptionUpdate(string? msisdn, string? subscriptionReqId, int? status, string? segment)
        {
            try
            {
                if (msisdn != null)
                {
                    var bkashSubVerification = await SubscriptionVerificationByRequestID(subscriptionReqId, msisdn);
                    var user = await _GameHubDbContext.TblKhelahobequizsubscriptions.Where(x => x.Msisdn == msisdn && x.SubscriptionRequestId == subscriptionReqId && x.ServiceType == segment).FirstOrDefaultAsync();
                    if (user == null)
                    {
                        await _GameHubDbContext.TblKhelahobequizsubscriptions.AddAsync(new TblKhelahobequizsubscription
                        {
                            Msisdn = msisdn,
                            RegDate = DateTime.Now,
                            RegStatus = status,
                            SubscriptionRequestId = subscriptionReqId,
                            TimeStamp = DateTime.Now,
                            IsValidate = bkashSubVerification?.status == "SUCCEEDED" ? 1 : 0,
                            ServiceType = segment
                        });
                        await _GameHubDbContext.SaveChangesAsync();
                    } else
                    {
                        user.RegStatus = status;
                        user.IsValidate = bkashSubVerification?.status == "SUCCEEDED" ? 1 : 0;
                        await _GameHubDbContext.SaveChangesAsync();
                    }
                    
                    return true;
                }
            }
            catch (Exception ex)
            {
            }
            return false;
        }

        public async Task<ApiResponse> KhelahobeQuizOnlySubscriptionCheck(string msisdn, string segment)
        {
            var response = new ApiResponse();
            if (msisdn != null && msisdn != "")
            {
                try
                {
                     var user = await _GameHubDbContext.TblKhelahobequizsubscriptions
    .Where(x => x.Msisdn == msisdn && (segment == "special" ? x.ServiceType == "special" : x.ServiceType != "special") && x.DeactivationDate == null && x.RegStatus == 1)
    .OrderByDescending(x => x.TimeStamp)
    .FirstOrDefaultAsync();

                    if (user != null)
                    {
                       response.Data = new
                            {
                                isSubscribed = true,
                            };
                    } else
                    {
                        response.Data = new
                        {
                            isSubscribed = false,
                        };
                    }
                    response.Status = "Success";
                    response.StatusCode = 200;

                    return response;
                }
                catch (Exception ex)
                {
                }
            }
            return response;
        }
        //public async Task<ApiResponse> KhelahobeQuizResultCheck(string msisdn)
        //{
        //    var response = new ApiResponse();
        //    if (msisdn != null && msisdn != "")
        //    {
        //        try
        //        {
        //            var result = await _KhelaHobeDBContext.sp_getLastQuizScoreByMsisdn.FromSqlRaw($"call sp_getLastQuizScoreByMsisdn(@p_msisdn)", new MySqlParameter("p_msisdn", msisdn)).ToListAsync();
                    
        //            response.Status = "Success";
        //            response.StatusCode = 200;
        //            response.Data = result.Count > 0 ? result[0].score : null;

        //            return response;
        //        }
        //        catch (Exception ex)
        //        {
        //        }
        //    }
        //    return response;
        //}
        //public async Task<ApiResponse> UpdateQuizAnswerSummaryByMsisdn(string msisdn)
        //{
        //    var response = new ApiResponse();
        //    if (msisdn != null && msisdn != "" && msisdn != "false")
        //    {
        //        try
        //        {
        //            await _KhelaHobeDBContext.Database.ExecuteSqlInterpolatedAsync($"call `sp_UpdateQuizAnswerSummaryByMsisdn` ({msisdn})");

        //            response.Status = "Success";
        //            response.StatusCode = 200;
        //            response.Data = "Saved Successfully";
        //            return response;
        //        }
        //        catch (Exception ex)
        //        {
        //        }
        //    }
        //    return response;
        //}

        public async Task<ApiResponse> getQuizLeaderBoardBasedOnDate(string? filtertype, string? msisdn)
        {
            var response = new ApiResponse();
            if (filtertype != null)
            {
                try
                {
                    var top3Winners = new List<sp_getQuizLeaderBoardBasedOnDate>();
                    var restOfWinners = new List<sp_getQuizLeaderBoardBasedOnDate>();
                    var personalData = new sp_getQuizLeaderBoardBasedOnDate();

                    string reportDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
                    if (filtertype != null && filtertype == "today")
                    {
                        //reportDate = DateTime.UtcNow.AddHours(6).ToString("yyyy-MM-dd");
                        reportDate = DateTime.Now.ToString("yyyy-MM-dd");
                    } 
                    else if (filtertype != null && filtertype == "yesterday")
                    {
                        //reportDate = DateTime.UtcNow.AddDays(-1).AddHours(6).ToString("yyyy-MM-dd");
                        reportDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        reportDate = "month";
                    }

                    //var leaderBoard = await _KhelaHobeDBContext.sp_getQuizLeaderBoardBasedOnDate.FromSqlInterpolated($"call `sp_getQuizLeaderBoardBasedOnDateUpdated` ({reportDate})").ToListAsync();

                    var leaderBoard = await _GameHubDbContext.sp_getQuizLeaderBoardBasedOnDate
                        .FromSqlRaw("SELECT * FROM sp_getperfectsquaregameleaderboardbasedondate({0})", reportDate)
                        .ToListAsync();


                    if (leaderBoard.Count > 0)
                    {
                        var top3 = leaderBoard.Take(3).ToList();
                        if (top3.Count > 0) top3Winners.AddRange(top3);

                        var othersWinners = leaderBoard.Skip(3).ToList();
                        if (msisdn.Length == 11)
                        {
                            var formattedMsisdn = msisdn.Substring(0, 3) + "***" + msisdn.Substring(msisdn.Length - 3);

                            var personal = leaderBoard.Where(x => x.Msisdn == formattedMsisdn).FirstOrDefault();
                            if (personal != null)
                            {
                                personalData = personal;
                            }
                            else
                            {
                                personalData = null;
                            }
                        }
                        else
                        {
                            personalData = null;
                        }

                        restOfWinners.AddRange(othersWinners);
                    }



                    response.Status = "Success";
                    response.StatusCode = 200;
                    response.Data = new {
                        top3 = top3Winners,
                        other = restOfWinners,
                        personalData = personalData
                    };
                    return response;
                }
                catch (Exception ex)
                {
                }
            }
            return response;
        }
         public async Task<ApiResponse> getQuizLeaderBoardBasedOnDate_special(string? filtertype, string? msisdn)
        {
            var response = new ApiResponse();
            if (filtertype != null)
            {
                try
                {
                    var top3Winners = new List<sp_getQuizLeaderBoardBasedOnDate>();
                    var restOfWinners = new List<sp_getQuizLeaderBoardBasedOnDate>();
                    var personalData = new sp_getQuizLeaderBoardBasedOnDate();

                    string reportDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
                    if (filtertype != null && filtertype == "today")
                    {
                        //reportDate = DateTime.UtcNow.AddHours(6).ToString("yyyy-MM-dd");
                        reportDate = DateTime.Now.ToString("yyyy-MM-dd");
                    } 
                    else if (filtertype != null && filtertype == "yesterday")
                    {
                        //reportDate = DateTime.UtcNow.AddDays(-1).AddHours(6).ToString("yyyy-MM-dd");
                        reportDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        reportDate = "month";
                    }

                    //var leaderBoard = await _KhelaHobeDBContext.sp_getQuizLeaderBoardBasedOnDate.FromSqlInterpolated($"call `sp_getQuizLeaderBoardBasedOnDateUpdated_special` ({reportDate})").ToListAsync();

                    var leaderBoard = await _GameHubDbContext.sp_getQuizLeaderBoardBasedOnDate
                        .FromSqlRaw("SELECT * FROM sp_getQuizLeaderBoardBasedOnDateUpdated_special({0})", reportDate)
                        .ToListAsync();


                    if (leaderBoard.Count > 0)
                    {
                        var top3 = leaderBoard.Take(3).ToList();
                        if (top3.Count > 0) top3Winners.AddRange(top3);

                        var othersWinners = leaderBoard.Skip(3).ToList();
                        if (msisdn.Length == 11)
                        {
                            var formattedMsisdn = msisdn.Substring(0, 3) + "***" + msisdn.Substring(msisdn.Length - 3);

                            var personal = leaderBoard.Where(x => x.Msisdn == formattedMsisdn).FirstOrDefault();
                            if (personal != null)
                            {
                                personalData = personal;
                            }
                            else
                            {
                                personalData = null;
                            }
                        }
                        else
                        {
                            personalData = null;
                        }

                        restOfWinners.AddRange(othersWinners);
                    }



                    response.Status = "Success";
                    response.StatusCode = 200;
                    response.Data = new {
                        top3 = top3Winners,
                        other = restOfWinners,
                        personalData = personalData
                    };
                    return response;
                }
                catch (Exception ex)
                {
                }
            }
            return response;
        }

        public async Task<BkashSubscriptionResponseModel> CreateSubscription(string msisdn, string campaign_url, string segment)
        {
            try
            {
                var headerReferer = _contextHttp.HttpContext.Request.Headers["Referer"].ToString();

                if (headerReferer.Contains("http://localhost:5173/") || headerReferer.Contains("khelaahobe.com") || headerReferer.Contains("localhost:5280") || headerReferer.Contains("stg.khelaahobe.com"))
                {
                    var uid = await _GameHubDbContext.TblKhelahobeuserinfos.Where(x => x.Msisdn == msisdn).Select(x => x.Id).FirstOrDefaultAsync();

                    var client = new HttpClient();
                    var requestUrl = _configuration.GetSection("BkashPaymentAPiConfig:BkashApiURL").Value + _configuration.GetSection("BkashPaymentAPiConfig:SubscriptionApi").Value;
                    var request = new HttpRequestMessage(HttpMethod.Post, requestUrl);
                    var amount = 24;
                   var uri = new Uri(campaign_url);

    // Build the scheme + host part (keeps http/https and www as is)
    string domainOnly = $"{uri.Scheme}://{uri.Host}";
                   
                    if (segment == "quiz")
                    {
                        amount = 24;
                    }
                    else
                    {
                        amount = 29;
                    }
                    var requestModel = new
                    {
                        user_id = uid,
                        msisdn = msisdn,
                        type = segment,
                        //url = "https://khelaahobe.com/payment-success",
                        url = domainOnly,
                        campaign_url = campaign_url,
                        amount = amount

                    };

                    var check = JsonConvert.SerializeObject(requestModel);
                    var content = new StringContent(JsonConvert.SerializeObject(requestModel), null, "Application/json");
                    request.Content = content;
                    var result = await client.SendAsync(request);
                    result.EnsureSuccessStatusCode();
                    //  Console.WriteLine(await result.Content.ReadAsStringAsync());
                    var res = await result.Content.ReadAsStringAsync();
                    var ConvertedResult = JsonConvert.DeserializeObject<BkashSubscriptionResponseModel>(res);
                    //response = oltServiceModel.data;

                    return ConvertedResult;
                }
            }
            catch (Exception ex)
            {

            }
            return new BkashSubscriptionResponseModel();
        }

        public async Task<BkashSubscriptionResponseModel> CreateSubscriptionCampaign(string msisdn, string campaign_url, string segment)
        {
            try
            {
                var headerReferer = _contextHttp.HttpContext.Request.Headers["Referer"].ToString();

                if (headerReferer.Contains("http://localhost:5173/") || headerReferer.Contains("khelaahobe.com") || headerReferer.Contains("localhost:5280") || headerReferer.Contains("stg.khelaahobe.com"))
                {
                    var uid = await _GameHubDbContext.TblKhelahobeuserinfos.Where(x => x.Msisdn == msisdn).Select(x => x.Id).FirstOrDefaultAsync();
                    var client = new HttpClient();
                    var requestUrl = _configuration.GetSection("BkashPaymentAPiConfig:BkashApiURL").Value + _configuration.GetSection("BkashPaymentAPiConfig:SubscriptionApiWithFirstPayment").Value;
                    var request = new HttpRequestMessage(HttpMethod.Post, requestUrl);
                    var amount = 24;
                   var uri = new Uri(campaign_url);

    // Build the scheme + host part (keeps http/https and www as is)
    string domainOnly = $"{uri.Scheme}://{uri.Host}";
                   
                    if (segment == "quiz")
                    {
                        amount = 24;
                    }
                    else
                    {
                        amount = 29;
                    }
                    var requestModel = new
                    {
                        user_id = uid,
                        msisdn = msisdn,
                        type = "WITH_PAYMENT",
                        //url = "https://khelaahobe.com/payment-success",
                        url = domainOnly,
                        campaign_url = campaign_url,
                        amount = amount,
                        first_payment = 15

                    };

                    var check = JsonConvert.SerializeObject(requestModel);
                    var content = new StringContent(JsonConvert.SerializeObject(requestModel), null, "Application/json");
                    request.Content = content;
                    var result = await client.SendAsync(request);
                    result.EnsureSuccessStatusCode();
                    //  Console.WriteLine(await result.Content.ReadAsStringAsync());
                    var res = await result.Content.ReadAsStringAsync();
                    var ConvertedResult = JsonConvert.DeserializeObject<BkashSubscriptionResponseModel>(res);
                    //response = oltServiceModel.data;

                    return ConvertedResult;
                }
            }
            catch (Exception ex)
            {

            }
            return new BkashSubscriptionResponseModel();
        }

        public async Task<CancelSubscriptionResponseModel> CancelSubscription(string msisdn, string segment)
        {
            try
            {
                var headerReferer = _contextHttp.HttpContext.Request.Headers["Referer"].ToString();

                if (headerReferer.Contains("http://localhost:5173/") || headerReferer.Contains("khelaahobe.com") || headerReferer.Contains("localhost:7125") || headerReferer.Contains("stg.khelaahobe.com"))
                {
                    //var uid = await _KhelaHobeDBContext.tbl_khelahobeuserinfo.Where(x => x.Msisdn == msisdn).Select(x => x.Id).FirstOrDefaultAsync();
                    var SubSInfo = await _GameHubDbContext.TblKhelahobequizsubscriptions.Where(x => x.Msisdn == msisdn && x.RegStatus == 1 && x.ServiceType == segment).FirstOrDefaultAsync();
                    if (SubSInfo != null)
                    {
                        var subResponse = await SubscriptionVerificationByRequestID(SubSInfo.SubscriptionRequestId, msisdn);
                        var subId = subResponse.status.ToUpper() == "SUCCEEDED" ? subResponse.id : null;
                        var client = new HttpClient();
                        var requestUrl = _configuration.GetSection("BkashPaymentAPiConfig:BkashApiURL").Value + _configuration.GetSection("BkashPaymentAPiConfig:CancelSubscriptionApi").Value + "?subscriptionId=" + subId +"&msisdn="+msisdn;
                        var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
                        var result = await client.SendAsync(request);
                        result.EnsureSuccessStatusCode();
                        //  Console.WriteLine(await result.Content.ReadAsStringAsync());
                        var res = await result.Content.ReadAsStringAsync();
                        var ConvertedResult = JsonConvert.DeserializeObject<CancelSubscriptionResponseModel>(res);
                        //response = oltServiceModel.data;
                        if (ConvertedResult.subscriptionStatus == "CANCELLED")
                        {
                            SubSInfo.RegStatus = -1;
                            await _GameHubDbContext.SaveChangesAsync();
                        }
                        return ConvertedResult;
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return new CancelSubscriptionResponseModel();
        }

        public async Task<SubVerifByRequestIDResponseModel> SubscriptionVerificationByRequestID(string subRequestId, string msisdn)
        {
            try
            {
                var headerReferer = _contextHttp.HttpContext.Request.Headers["Referer"].ToString();

                if (headerReferer.Contains("http://localhost:5173/") || headerReferer.Contains("khelaahobe.com") || headerReferer.Contains("localhost:7125") || headerReferer.Contains("stg.khelaahobe.com"))
                {
                    //var uid = await _KhelaHobeDBContext.tbl_khelahobeuserinfo.Where(x => x.Msisdn == msisdn).Select(x => x.Id).FirstOrDefaultAsync();
                    var client = new HttpClient();
                    var requestUrl = _configuration.GetSection("BkashPaymentAPiConfig:BkashApiURL").Value + _configuration.GetSection("BkashPaymentAPiConfig:SubVerifByRequestID").Value + "?subscriptionRequestId=" + subRequestId + "&msisdn="+ msisdn;
                    var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
                    var result = await client.SendAsync(request);
                    result.EnsureSuccessStatusCode();
                    //  Console.WriteLine(await result.Content.ReadAsStringAsync());
                    var res = await result.Content.ReadAsStringAsync();
                    var ConvertedResult = JsonConvert.DeserializeObject<SubVerifByRequestIDResponseModel>(res);
                    //response = oltServiceModel.data;

                    return ConvertedResult;
                }
            }
            catch (Exception ex)
            {

            }
            return new SubVerifByRequestIDResponseModel();
        }

        public async Task<SubVerifBySubscriptionIDResponseModel> SubscriptionVerificationBySubscriptionID(string msisdn)
        {
            try
            {
                var SubSInfo = await _GameHubDbContext.TblKhelahobequizsubscriptions.Where(x => x.Msisdn == msisdn).FirstOrDefaultAsync();
                if (SubSInfo != null)
                {
                    var subResponse = await SubscriptionVerificationByRequestID(SubSInfo.SubscriptionRequestId,msisdn);
                    var subId = subResponse.status.ToUpper() == "SUCCEEDED" ? subResponse.id : null;
                    var client = new HttpClient();
                    var requestUrl = _configuration.GetSection("BkashPaymentAPiConfig:BkashApiURL").Value + _configuration.GetSection("BkashPaymentAPiConfig:SubVerifBySubscriptionID").Value + "?subscriptionId=" + subId;
                    var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
                    var result = await client.SendAsync(request);
                    result.EnsureSuccessStatusCode();
                    //  Console.WriteLine(await result.Content.ReadAsStringAsync());
                    var res = await result.Content.ReadAsStringAsync();
                    var ConvertedResult = JsonConvert.DeserializeObject<SubVerifBySubscriptionIDResponseModel>(res);
                    //response = oltServiceModel.data;
                    return ConvertedResult;
                }
            }
            catch (Exception ex)
            {

            }
            return new SubVerifBySubscriptionIDResponseModel();
        }


        public async Task<ApiResponse> getWinnerListBasedOnQuizOrGame(string? filtertype, string? msisdn)
        {
            var response = new ApiResponse();
            if (filtertype != null)
            {
                try
                {
                    var top3Winners = new List<sp_getQuizLeaderBoardBasedOnDate>();
                    var restOfWinners = new List<sp_getQuizLeaderBoardBasedOnDate>();
                    var personalData = new sp_getQuizLeaderBoardBasedOnDate();

                  

                    //var leaderBoard = await _KhelaHobeDBContext.sp_getQuizLeaderBoardBasedOnDate.FromSqlInterpolated($"call `crm_datewise_winnerlist_2` ({filtertype})").ToListAsync();

                    var leaderBoard = await _GameHubDbContext.sp_getQuizLeaderBoardBasedOnDate
                        .FromSqlRaw("SELECT * FROM crm_datewise_winnerlist_2({0})", filtertype)
                        .ToListAsync();


                    if (leaderBoard.Count > 0)
                    {
                        var top3 = leaderBoard.Take(3).ToList();
                        if (top3.Count > 0) top3Winners.AddRange(top3);

                        var othersWinners = leaderBoard.Skip(3).ToList();
                        if (msisdn.Length == 11)
                        {
                            var formattedMsisdn = msisdn.Substring(0, 3) + "***" + msisdn.Substring(msisdn.Length - 3);

                            var personal = leaderBoard.Where(x => x.Msisdn == formattedMsisdn).FirstOrDefault();
                            if (personal != null)
                            {
                                personalData = personal;
                            }
                            else
                            {
                                personalData = null;
                            }
                        }
                        else
                        {
                            personalData = null;
                        }

                        restOfWinners.AddRange(othersWinners);
                    }



                    response.Status = "Success";
                    response.StatusCode = 200;
                    response.Data = new
                    {
                        top3 = top3Winners,
                        other = restOfWinners,
                        personalData = personalData
                    };
                    return response;
                }
                catch (Exception ex)
                {
                }
            }
            return response;
        }



    }
}
