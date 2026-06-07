using Infrastructure.Helpers.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helpers.Services.ServiceInterface
{
    public interface IGameFunctionality
    {
        Task<ApiResponse> getGameLeaderBoardBasedOnDate(string? filtereType, string? msisdn);
        //Task<ApiResponse> getGameLeaderBoardBasedOnDateTest(string? filtereType, string? msisdn);
        Task<ApiResponse> UpdateGameResult(GameResultModel? gameResultModel);
        Task<ApiResponse> getWordGuessWords();
    }
}
