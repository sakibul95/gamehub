using Infrastructure.Helpers.DataContext;
using Infrastructure.Helpers.Models.Common;
using Infrastructure.Helpers.Models.KhelaHobeDB.Entity;
using Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel;
using Infrastructure.Helpers.Models.GameHubDB.ResponseModel;
using Infrastructure.Helpers.Services.ServiceInterface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Services.ServiceImplementation
{
    public class GameFunctionalityService : IGameFunctionality
    {
        public readonly ApplicationDbContext _applicationDbContext;
        public readonly KhelaHobeDBContext _KhelaHobeDBContext;
        public readonly GameHubDbContext _GameHubDbContext;
        private readonly IHttpContextAccessor _contextHttp;
        public GameFunctionalityService(ApplicationDbContext applicationDbContext, KhelaHobeDBContext KhelaHobeDBContext, IHttpContextAccessor httpContext, GameHubDbContext gameHubDbContext)
        {
            _applicationDbContext = applicationDbContext;
            _KhelaHobeDBContext = KhelaHobeDBContext;
            _contextHttp = httpContext;
            _GameHubDbContext = gameHubDbContext;
        }

        public async Task<ApiResponse> getGameLeaderBoardBasedOnDate(string? filtertype, string? msisdn)
        {
            var response = new ApiResponse();
            if (filtertype != null)
            {
                try
                {
                    var top3Winners = new List<sp_getCricketDoodleGameLeaderBoardBasedOnDate>();
                    var restOfWinners = new List<sp_getCricketDoodleGameLeaderBoardBasedOnDate>();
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
                    var targetDateParameter = new MySqlParameter("@targetDate", DbType.String) { Value = reportDate };
                    var leaderBoard = await _GameHubDbContext.sp_getCricketDoodleGameLeaderBoardBasedOnDate
                        .FromSqlRaw("SELECT * FROM sp_getperfectsquaregameleaderboardbasedondate({0})", targetDateParameter)
                        .ToListAsync();
                    //var leaderBoard = await _KhelaHobeDBContext.sp_getCricketDoodleGameLeaderBoardBasedOnDate
                    //    .FromSqlRaw("CALL sp_getBasketBallGameLeaderBoardBasedOnDate({0})", targetDateParameter)
                    //    .ToListAsync();

                    //var leaderBoard = await _KhelaHobeDBContext.sp_getCricketDoodleGameLeaderBoardBasedOnDate.FromSqlInterpolated($"call sp_getCricketDoodleGameLeaderBoardBasedOnDate ({reportDate})").ToListAsync();

                    if (leaderBoard.Count > 0)
                    {
                        var top3 = leaderBoard.OrderByDescending(x => Convert.ToDouble(x.score)).Take(3).ToList();
                        if (top3.Count > 0) top3Winners.AddRange(top3);

                        //var othersWinners = leaderBoard.OrderByDescending(x => Convert.ToDouble(x.score)).Skip(3).Take(17).ToList();
                        var othersWinners = leaderBoard.OrderByDescending(x => Convert.ToDouble(x.score)).Skip(3).ToList();
                        if (othersWinners.Count > 0) restOfWinners.AddRange(othersWinners);

                        if (msisdn?.Length == 11)
                        {
                            var formattedMsisdn = msisdn.Substring(0, 3) + "***" + msisdn.Substring(msisdn.Length - 3);

                            var personal = leaderBoard.Where(x => x.msisdn == formattedMsisdn).FirstOrDefault();
                            if (personal != null)
                            {
                                personalData.Msisdn = personal.msisdn;
                                personalData.Name = personal.Name;
                                personalData.score = Convert.ToInt32(personal.score);
                                personalData.Round = Convert.ToInt32(personal.duration);
                                personalData.ImageName = personal.imageName;    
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

        //public async Task<ApiResponse> getGameLeaderBoardBasedOnDateTest(string? filtertype, string? msisdn)
        //{
        //    var response = new ApiResponse();
        //    if (filtertype != null)
        //    {
        //        try
        //        {
        //            var top3Winners = new List<sp_getCricketDoodleGameLeaderBoardBasedOnDate>();
        //            var restOfWinners = new List<sp_getCricketDoodleGameLeaderBoardBasedOnDate>();
        //            var personalData = new sp_getQuizLeaderBoardBasedOnDate();

        //            string reportDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
        //            if (filtertype != null && filtertype == "today")
        //            {
        //                //reportDate = DateTime.UtcNow.AddHours(6).ToString("yyyy-MM-dd");
        //                reportDate = DateTime.Now.ToString("yyyy-MM-dd");
        //            }
        //            else if (filtertype != null && filtertype == "yesterday")
        //            {
        //                //reportDate = DateTime.UtcNow.AddDays(-1).AddHours(6).ToString("yyyy-MM-dd");
        //                reportDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
        //            }
        //            else
        //            {
        //                reportDate = "month";
        //            }
        //            var targetDateParameter = new MySqlParameter("@targetDate", DbType.String) { Value = reportDate };
        //            var leaderBoard = await _KhelaHobeDBContext.sp_getCricketDoodleGameLeaderBoardBasedOnDate
        //                .FromSqlRaw("CALL sp_gameleaderboardtest({0})", targetDateParameter)
        //                .ToListAsync();
        //            //var leaderBoard = await _KhelaHobeDBContext.sp_getCricketDoodleGameLeaderBoardBasedOnDate
        //            //    .FromSqlRaw("CALL sp_getBasketBallGameLeaderBoardBasedOnDate({0})", targetDateParameter)
        //            //    .ToListAsync();

        //            //var leaderBoard = await _KhelaHobeDBContext.sp_getCricketDoodleGameLeaderBoardBasedOnDate.FromSqlInterpolated($"call sp_getCricketDoodleGameLeaderBoardBasedOnDate ({reportDate})").ToListAsync();

        //            if (leaderBoard.Count > 0)
        //            {
        //                var top3 = leaderBoard.OrderByDescending(x => Convert.ToDouble(x.score)).Take(3).ToList();
        //                top3Winners.AddRange(top3);

        //                var othersWinners = leaderBoard.OrderByDescending(x => Convert.ToDouble(x.score)).Skip(3).Take(17).ToList();
        //                restOfWinners.AddRange(othersWinners);

        //                if (msisdn?.Length == 11)
        //                {
        //                    var formattedMsisdn = msisdn.Substring(0, 3) + "***" + msisdn.Substring(msisdn.Length - 3);

        //                    var personal = leaderBoard.Where(x => x.msisdn == formattedMsisdn).FirstOrDefault();
        //                    if (personal != null)
        //                    {
        //                        personalData.Msisdn = personal.msisdn;
        //                        personalData.Name = personal.Name;
        //                        personalData.score = Convert.ToInt32(personal.score);
        //                        personalData.Round = Convert.ToInt32(personal.score);
        //                    }
        //                    else
        //                    {
        //                        personalData = null;
        //                    }
        //                }
        //                else
        //                {
        //                    personalData = null;
        //                }

        //            }



        //            response.Status = "Success";
        //            response.StatusCode = 200;
        //            response.Data = new
        //            {
        //                top3 = top3Winners,
        //                other = restOfWinners,
        //                personalData = personalData
        //            };
        //            return response;
        //        }
        //        catch (Exception ex)
        //        {
        //        }
        //    }
        //    return response;
        //}
        public async Task<ApiResponse> getWordGuessWords()
        {
            var response = new ApiResponse();
            
                try
                {
                    
                    var result = await _GameHubDbContext.tbl_wordguess
                        .ToListAsync();
                    

                    response.Status = "Success";
                    response.StatusCode = 200;
                    response.Data = result;
                    return response;
                }
                catch (Exception ex)
                {
                }
            
            return response;
        }



        public async Task<ApiResponse> UpdateGameResult(GameResultModel? gameResultModel)
        {
            var response = new ApiResponse();
            var headerReferer = _contextHttp.HttpContext.Request.Headers["Referer"].ToString();



            var userSubscription = await _KhelaHobeDBContext.tbl_khelahobequizsubscription.Where(x => x.Msisdn == gameResultModel.msisdn && x.serviceType != "special").OrderByDescending(x => x.LastChargeDate).FirstOrDefaultAsync();
            string status;
            DateTime today = DateTime.Today;


            if (userSubscription?.LastChargeDate != null)
            {
                DateTime lastPayment = userSubscription.LastChargeDate.Value.Date;
                status = (today.Subtract(lastPayment).TotalDays > 7) ? "inactive" : "active";
            }
            else
            {
                status = "inactive";
            }

            if (headerReferer.Contains("http://localhost:5173") || headerReferer.Contains("khelaahobe.com") || headerReferer.Contains("localhost:5280") || headerReferer.Contains("stg.khelaahobe.com"))
            {
                try
                {
                    await _KhelaHobeDBContext.tbl_game_data.AddAsync(new tbl_game_data()
                    {
                        gameName = gameResultModel.gameName,
                        msisdn = gameResultModel.msisdn,
                        duration = gameResultModel.duration,
                        Score1 = gameResultModel.Score1,
                        Score2 = gameResultModel.Score2,
                        Score3 = gameResultModel.Score3,
                        Score4 = headerReferer,//gameResultModel.Score4,
                        playDate = DateTime.Now,
                        
                        status = status,
                        lastpayment = userSubscription.LastChargeDate
                    });
                    await _KhelaHobeDBContext.SaveChangesAsync();

                    response.Data = "Data saved successfully";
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
