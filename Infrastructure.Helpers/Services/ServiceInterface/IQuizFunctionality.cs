using Infrastructure.Helpers.Models.Common;
//using Infrastructure.Helpers.Models.KhelaHobeDB.RequestModel;
//using Infrastructure.Helpers.Models.GameHubDB.RequestModel;
using Infrastructure.Helpers.Models.GameHubDB.ResponseModel;
//using Infrastructure.Helpers.Models.KhelaHobeDB.ResponseModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Services.ServiceInterface
{
    public interface IQuizFunctionality
    {
        Task<ApiResponse> GetQuizCategories();
        Task<ApiResponse> GetKhelaHobeBanners(string type, string pageName);
        //Task<ApiResponse> SavingQuizQuestion(QuizQuestionsSavingRequestModel quizQuestionsSavingRequestModel);
        //Task<ApiResponse> GetRandomOrCatQuiz(QuesSelectionModel quesSelectionModel);
        //Task<ApiResponse> SaveQuizAnswer(QuizAnswerModel quizAnswerModel);
        //Task<ApiResponse> SaveQuizAnswer_special(QuizAnswerModel quizAnswerModel);
        Task<ApiResponse> UserProfileInfo(string msisdn);
        Task<ApiResponse> KhelahobeQuizSubscriptionCheckWithBkashSubs(string msisdn, string? campaign_url, string? segment);
        Task<ApiResponse> KhelahobeQuizSubscriptionCheckWithBkashSubsCampaign(string msisdn, string? campaign_url, string? segment);
        Task<ApiResponse> KhelahobeQuizOnlySubscriptionCheck(string msisdn, string segment);
        //Task<ApiResponse> KhelahobeQuizResultCheck(string msisdn);
        //Task<ApiResponse> UpdateQuizAnswerSummaryByMsisdn(string msisdn);
        Task<ApiResponse> getQuizLeaderBoardBasedOnDate(string? filtereType, string? msisdn);
        Task<ApiResponse> getQuizLeaderBoardBasedOnDate_special(string? filtereType, string? msisdn);
        Task<ApiResponse> getWinnerListBasedOnQuizOrGame(string? filtereType, string? msisdn);
        Task<CancelSubscriptionResponseModel> CancelSubscription(string msisdn, string segment);
        Task<SubVerifByRequestIDResponseModel> SubscriptionVerificationByRequestID(string subRequestId,string msisdn);
        Task<SubVerifBySubscriptionIDResponseModel> SubscriptionVerificationBySubscriptionID(string msisdn);
        Task<bool> KhealhobeQuizSubscriptionUpdate(string? msisdn, string? subscriptionReqId, int? status, string? segment);
    }
}
