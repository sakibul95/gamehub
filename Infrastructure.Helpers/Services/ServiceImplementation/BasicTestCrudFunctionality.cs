using Infrastructure.Helpers.DataContext;
using Infrastructure.Helpers.Models.Common;
using Infrastructure.Helpers.Models.GameHubDB.Entity;
using Infrastructure.Helpers.Models.KhelaHobeDB.Entity;
using Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel;
using Infrastructure.Helpers.Models.KhelaHobeDB.ResponseModel;
using Infrastructure.Helpers.Services.ServiceInterface;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Services.ServiceImplementation
{
    public class BasicTestCrudFunctionality : IBasicTestCrudFunctionality
    {
        public readonly ApplicationDbContext _applicationDbContext;
        public readonly KhelaHobeDBContext _KhelaHobeDBContext;
        public readonly GameHubDbContext _GameHubDbContext;
        public readonly IQuizFunctionality _quizFunctionality;
        public BasicTestCrudFunctionality(ApplicationDbContext applicationDbContext, KhelaHobeDBContext KhelaHobeDBContext, IQuizFunctionality quizFunctionality, GameHubDbContext gameHubDbContext)
        {
            _applicationDbContext = applicationDbContext;
            _KhelaHobeDBContext = KhelaHobeDBContext;
            _quizFunctionality = quizFunctionality;
            _GameHubDbContext = gameHubDbContext;
        }

        public async Task<ApiResponse> GetStaticRules(string pagename)
        {
            var response = new ApiResponse();
            try
            {
                var result = await _GameHubDbContext.tbl_terms.Where(x => x.Pagename == pagename).ToListAsync();
                if (result != null)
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
        
        public async Task<ApiResponse> userProfile(string msisdn)
        {
            var response = new ApiResponse();
            var userProfileResponseModel = new UserProfileResponseModel();
            try
            {
                //userInfo portion
                var userInfo = await _GameHubDbContext.TblKhelahobeuserinfos.Where(x => x.Msisdn == msisdn).OrderByDescending(x => Convert.ToInt64(x.Id)).FirstOrDefaultAsync();

                //var userSubscription = await _KhelaHobeDBContext.tbl_khelahobequizsubscription.Where(x => x.Msisdn == msisdn && x.serviceType != "special").OrderByDescending(x => Convert.ToInt64(x.Id)).FirstOrDefaultAsync();

                //// Quiz Portion
                ////var DailyQuizRounds = await _KhelaHobeDBContext.tbl_quizanswersummary.Where(x => x.TimeStamp.Value.Date == DateTime.Now.Date && x.Msisdn == msisdn).ToListAsync();
                ////var roundPlayed = DailyQuizRounds.Max(x => x.Round);
                ////var dailyQuizPoint = DailyQuizRounds.Where(x => x.Round == roundPlayed).FirstOrDefault();

                //var bestQuizPoint = await _KhelaHobeDBContext.sp_getLastQuizScoreByMsisdn.FromSqlRaw($"call sp_getLastQuizScoreByMsisdn(@p_msisdn)", new MySqlParameter("p_msisdn", msisdn)).ToListAsync();

                //var subResponse = new SubVerifByRequestIDResponseModel();
                //if (userSubscription != null)
                //{
                //    subResponse = await _quizFunctionality.SubscriptionVerificationByRequestID(userSubscription.SubscriptionRequestId,msisdn);
                //}


                ////var monthlyQuizPoint = await _KhelaHobeDBContext.tbl_quizanswersummary.Where(x => x.TimeStamp.Value.Year == DateTime.UtcNow.AddHours(6).Year 
                ////                                                                             && x.TimeStamp.Value.Month == DateTime.UtcNow.AddHours(6).Month 
                ////                                                                             && x.Msisdn == msisdn);

                //// Game Portion

                //var gamePoint = await _KhelaHobeDBContext.tbl_game_data.Where(x => x.playDate.Value.Date == DateTime.Now.Date && x.msisdn == msisdn && x.gameName == "fruitninja").OrderByDescending(x => Convert.ToInt64(x.Score1)).Select(x => x.Score1).FirstOrDefaultAsync();
                /////
                //// Payment Portion


                /////

                //if (userInfo != null)
                //{
                //    userProfileResponseModel.msisdn = userInfo.Msisdn;
                //    userProfileResponseModel.name = userInfo.Name;
                //    userProfileResponseModel.imageName = userInfo.ImageName;
                //    //userProfileResponseModel.quizRoundPlayed = roundPlayed;
                //    //userProfileResponseModel.dailyQuizPoints = dailyQuizPoint?.rightAns.ToString();
                //    userProfileResponseModel.dailyQuizPoints = bestQuizPoint?.Count > 0 ? bestQuizPoint[0].score.ToString() : null;
                //    userProfileResponseModel.dailyGamePoints = gamePoint;
                //    userProfileResponseModel.status = userSubscription?.RegStatus;
                //    userProfileResponseModel.nextPaymentDate = subResponse?.nextPaymentDate;
                //    try
                //    {
                //        userProfileResponseModel.previousPaymentDate = userSubscription?.LastChargeDate?.ToString("yyyy-MM-dd") ?? "N/A";


                //        //userProfileResponseModel.previousPaymentDate = Convert.ToDateTime(subResponse?.nextPaymentDate).AddDays(-6).ToString("yyyy-MM-dd");

                //    }
                //    catch (Exception ex)
                //    {
                //        userProfileResponseModel.previousPaymentDate = null;
                //    }
                    
                //}
                



                if (userInfo != null)
                {
                    response.StatusCode = 200;
                    response.Status = "Success";
                    response.Data = userProfileResponseModel;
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
        public async Task<ApiResponse> UpdateUserProfile(UpdateUserProfileRequestModel updateUserProfile)
        {
            var response = new ApiResponse();

            try
            {
                if (updateUserProfile.Msisdn != null && updateUserProfile.Msisdn != "")
                {
                    var userinfo = await _KhelaHobeDBContext.tbl_khelahobeuserinfo.Where(x => x.Msisdn == updateUserProfile.Msisdn).FirstOrDefaultAsync();
                    if (userinfo != null)
                    {
                        userinfo.Name = updateUserProfile.Name;
                        userinfo.ImageName = updateUserProfile.ImageName;
                        await _KhelaHobeDBContext.SaveChangesAsync();
                    }
                    var updatedResponse = await userProfile(updateUserProfile.Msisdn);
                    return updatedResponse;
                }
            }
            catch (Exception ex)
            {
            }

            return response;
        }
        
        public async Task<ApiResponse> userScoreForProfilePopUp(string msisdn)
        {
            var response = new ApiResponse();
            var userProfileResponseModel = new UserProfileResponseModel();
            try
            {
                //userInfo portion
                var userInfo = await _KhelaHobeDBContext.tbl_khelahobeuserinfo.Where(x => x.Msisdn == msisdn).OrderByDescending(x => Convert.ToInt64(x.Id)).FirstOrDefaultAsync();

                // Quiz Portion
                var DailyQuizRounds = await _KhelaHobeDBContext.tbl_quizanswersummary.Where(x => x.TimeStamp.Value.Date == DateTime.UtcNow.AddHours(6).Date && x.Msisdn == msisdn).OrderByDescending(x => Convert.ToInt64(x.Id)).ToListAsync();
                var roundPlayed = DailyQuizRounds.Max(x => x.Round);
                var dailyQuizPoint = DailyQuizRounds.OrderByDescending(x => x.rightAns).FirstOrDefault();

                //var monthlyQuizPoint = await _KhelaHobeDBContext.tbl_quizanswersummary.Where(x => x.TimeStamp.Value.Year == DateTime.UtcNow.AddHours(6).Year 
                //                                                                             && x.TimeStamp.Value.Month == DateTime.UtcNow.AddHours(6).Month 
                //                                                                             && x.Msisdn == msisdn);

                // Game Portion

                ///
                // Payment Portion
                var userSubscription = await _KhelaHobeDBContext.tbl_khelahobequizsubscription.Where(x => x.Msisdn == msisdn && x.serviceType != "special" && x.RegStatus == 1).OrderByDescending(x => x.LastChargeDate).FirstOrDefaultAsync();
var userSubscription2 = await _KhelaHobeDBContext.tbl_khelahobequizsubscription.Where(x => x.Msisdn == msisdn && x.serviceType == "special"  && x.RegStatus == 1).OrderByDescending(x => x.LastChargeDate).FirstOrDefaultAsync();
               
                string status;
                string status_special;
                int active;
                int active_special;
                string nextpayment = "N/A";
                string nextpayment_special = "N/A";
                DateTime today = DateTime.Today;
                if (userSubscription != null)
                {
                    if (userSubscription?.LastChargeDate != null)
                    {
                        DateTime lastPayment = userSubscription.LastChargeDate.Value.Date;
                        status = (today.Subtract(lastPayment).TotalDays > 7) ? "inactive" : "active";
                        active = 1;

                        if (userSubscription.SubscriptionRequestId != null)
                        {
                            var param = new MySqlParameter("p_SubscriptionRequestId", userSubscription.SubscriptionRequestId);

var result = await _KhelaHobeDBContext.Database
    .SqlQueryRaw<string>("CALL GetNextPayment(@p_SubscriptionRequestId)", param)
    .ToListAsync();

nextpayment = result.FirstOrDefault() ?? "N/A";
                        }
                    }
                    else
                    {
                        status = "inactive";
                        active = 1;
                    }
                }
                else
                {
                     status = "inactive";
                     active = 0;
                }

                if (userSubscription2 != null)
                {
                    if (userSubscription2?.LastChargeDate != null)
                    {
                        DateTime lastPayment_special = userSubscription2.LastChargeDate.Value.Date;
                        status_special = (today.Subtract(lastPayment_special).TotalDays > 7) ? "inactive" : "active";
                        active_special = 1;

                       if (userSubscription2.SubscriptionRequestId != null)
                        {
                            var param = new MySqlParameter("p_SubscriptionRequestId", userSubscription2.SubscriptionRequestId);

var result = await _KhelaHobeDBContext.Database
    .SqlQueryRaw<string>("CALL GetNextPayment(@p_SubscriptionRequestId)", param)
    .ToListAsync();

nextpayment = result.FirstOrDefault() ?? "N/A";
                        }


                    }
                    else
                    {
                        status_special = "inactive";
                        active_special = 1;
                    }
                }
                else
                {
                    status_special = "inactive";
                    active_special = 0;
                }
                




                if (userInfo != null)
                {
                    response.StatusCode = 200;
                    response.Status = "Success";
                    response.Data = new
                    {
                        user = userInfo,
                        quizPoint = dailyQuizPoint,
                        gamePoint = "",
                        lastpayent = userSubscription?.LastChargeDate?.ToString("yyyy-MM-dd") ?? "N/A",
                        lastpayment_special = userSubscription2?.LastChargeDate?.ToString("yyyy-MM-dd") ?? "N/A",
                        nextPaymentDate = nextpayment,
                        nextPaymentDate_special = nextpayment_special,
                        activity = status,
                        activity_special = status_special,
                        status_special = active_special,
                        status = active
                    }
                ;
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
        public async Task<ApiResponse> userSubVerifByRequestID()
        {
            var response = new ApiResponse();
            try
            {
                
                var subreqList = await _KhelaHobeDBContext.tbl_tempSubReqStatus.Where(x => x.Status == 0).Take(10).ToListAsync();

                if (subreqList.Count > 0)
                {
                    foreach (var item in subreqList)
                    {
                        var resp = await _quizFunctionality.SubscriptionVerificationByRequestID(item.SubscriptionRequestId,"01966113178");
                        if (resp != null)
                        {
                            await _KhelaHobeDBContext.tbl_SubVerifByRequestIDResponse.AddAsync(new tbl_SubVerifByRequestIDResponse
                            {
                                id = resp.id
                                ,
                                createdAt = resp.createdAt
                                ,
                                modifiedAt = resp.modifiedAt
                                ,
                                subscriptionRequestId = resp.subscriptionRequestId
                                ,
                                requesterId = resp.requesterId
                                ,
                                serviceId = resp.serviceId
                                ,
                                paymentType = resp.paymentType
                                ,
                                subscriptionType = resp.subscriptionType
                                
                                ,
                                amount = resp.amount
                                ,
                                firstPaymentAmount = resp.firstPaymentAmount
                                ,
                                maxCapRequired = resp.maxCapRequired
                                ,
                                maxCapAmount = resp.maxCapAmount
                                ,
                                frequency = resp.frequency
                                ,
                                startDate = resp.startDate
                                ,
                                expiryDate = resp.expiryDate
                                ,
                                merchantId = resp.merchantId
                                ,
                                payerType = resp.payerType
                                ,
                                payer = resp.payer
                                ,
                                currency = resp.currency
                                ,
                                nextPaymentDate = resp.nextPaymentDate
                                ,
                                status = resp.status
                                ,
                                subscriptionReference = resp.subscriptionReference
                                ,
                                extraParams = resp.extraParams
                                ,
                                cancelledBy = resp.cancelledBy
                                ,
                                cancelledTime = resp.cancelledTime
                                ,
                                enabled = resp.enabled
                                ,
                                active = resp.active
                                ,
                                expired = resp.expired
                                ,
                                rrule = resp.rrule
                                ,
                                reason = resp.reason
                                ,
                                errorCode = resp.errorCode
                                ,
                                timeStamp = resp.timeStamp
                            });

                            /// need to modify mechanism to update data of the table
                            item.Status = 1;
                        }
                    }
                    await _KhelaHobeDBContext.SaveChangesAsync();
                }


                response.StatusCode = 200;
                response.Status = "Success";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Data = ex.StackTrace;
                return response;
            }
        }
        public async Task<ApiResponse> SaveLog(string mobno, string campaignKey, string cname, string theme, string srcurl, string userAgent, string queryString, string ip)
        {
            var response = new ApiResponse();
            try
            {
                mobno = string.IsNullOrWhiteSpace(mobno) ? "" : mobno;
                var splitedString = queryString.Split("srcurl=");

                await _GameHubDbContext.tbl_all_log.AddAsync(new tbl_all_log
                {
                    Apn = "GameHub",
                    DeviceIp = ip,
                    Msisdn = mobno,
                    //Os = HS_OS,
                    PortalFullnShort = "GameHub",
                    ServiceRequest = "GameHub",
                    SourceUrl = splitedString.Length > 1 ? splitedString[1] : srcurl,
                    TimeStamp = DateTime.Now,
                    UaprofileUrl = userAgent,
                    ThemeId = theme,
                    Ckey = campaignKey,
                    CamName = cname
                });
                await _GameHubDbContext.SaveChangesAsync();

                response.StatusCode = 200;
                response.Status = "Success";
                response.Data = "Log Saved Successfully.";
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Data = ex.StackTrace;
                return response;
            }
            return response;
        }

    }
}
