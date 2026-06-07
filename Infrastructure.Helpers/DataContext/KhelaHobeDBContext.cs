using Microsoft.EntityFrameworkCore;
using Infrastructure.Helpers.Models.KhelaHobeDB.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Helpers.Models.KhelaHobeDB.ResponseModel;

namespace Infrastructure.Helpers.DataContext
{
    public class KhelaHobeDBContext : DbContext
    {
        public KhelaHobeDBContext()
        {
        }

        public KhelaHobeDBContext(DbContextOptions<KhelaHobeDBContext> options)
            : base(options)
        {
        }

        #region Tables
        public DbSet<TblQuestioncategory> tbl_questioncategory { get; set; }
        public DbSet<tbl_KhelaHobeUserInfo> tbl_khelahobeuserinfo { get; set; }
        public DbSet<tbl_KhelaHobeTerms> tbl_khelahobeterms { get; set; }
        public DbSet<tbl_quizQuestions> tbl_quizquestions { get; set; }
        public DbSet<tbl_QuizPlayCount> tbl_quizplaycount { get; set; }
        public DbSet<tbl_khelahobebanners> tbl_khelahobebanners { get; set; }
        public DbSet<tbl_all_log_khelahobe> tbl_all_log_khelahobe { get; set; }
        public DbSet<tbl_QuizAnswer> tbl_quizanswer { get; set; }
        public DbSet<tbl_QuizAnswer_Special> tbl_quizanswer_special { get; set; }
        public DbSet<tbl_quizanswersummary> tbl_quizanswersummary { get; set; }
        public DbSet<tbl_game_data> tbl_game_data { get; set; }
        public DbSet<tbl_SubVerifByRequestIDResponse> tbl_SubVerifByRequestIDResponse { get; set; }
        public DbSet<tbl_tempSubReqStatus> tbl_tempSubReqStatus { get; set; }

        #endregion

        #region Procedures
        public DbSet<sp_getQuizLeaderBoardBasedOnDate> sp_getQuizLeaderBoardBasedOnDate { get; set; }
        public DbSet<sp_getCricketDoodleGameLeaderBoardBasedOnDate> sp_getCricketDoodleGameLeaderBoardBasedOnDate { get; set; }
        public DbSet<tbl_KhelaHobeQuizSubscription> tbl_khelahobequizsubscription { get; set; }
        public DbSet<sp_getLastQuizScoreByMsisdnResponseModel> sp_getLastQuizScoreByMsisdn { get; set; }

        #endregion

        public virtual DbSet<quizQuestionsModel> quizQuestionsModels { get; set; }
        //public virtual DbSet<Bkashsecret> Bkashsecrets { get; set; }
        //public virtual DbSet<Questionlist1> Questionlist1s { get; set; }
        //public virtual DbSet<Sessiondatum> Sessiondata { get; set; }
        //public virtual DbSet<Subscriptionrequestdatasv3> Subscriptionrequestdatasv3s { get; set; }
        
        //public virtual DbSet<TblBkashhappyhour> TblBkashhappyhours { get; set; }
        //public virtual DbSet<TblContactMessage> TblContactMessages { get; set; }
        //public virtual DbSet<TblGamescore> TblGamescores { get; set; }
        
        //public virtual DbSet<TblJhotpotanswerforspecialquiz> TblJhotpotanswerforspecialquizzes { get; set; }
        
        //public virtual DbSet<TblJhotpotplaycountforspecialquiz> TblJhotpotplaycountforspecialquizzes { get; set; }
        //public virtual DbSet<TblLivequizvideoquestionslist> TblLivequizvideoquestionslists { get; set; }
        //public virtual DbSet<TblPointtransaction> TblPointtransactions { get; set; }
        
        
        //public virtual DbSet<TblQuestionmanagementchild> TblQuestionmanagementchildren { get; set; }
        //public virtual DbSet<TblQuestionmanagementparent> TblQuestionmanagementparents { get; set; }
        
        //public virtual DbSet<TblQuizmasterunsubscriptionnew> TblQuizmasterunsubscriptionnews { get; set; }
        //public virtual DbSet<TblQuizstarlivevideoquizschedule> TblQuizstarlivevideoquizschedules { get; set; }
        //public virtual DbSet<TblQuizstarlivevideoquizscheduledetail> TblQuizstarlivevideoquizscheduledetails { get; set; }
        //public virtual DbSet<TblQuizstarquestiontimer> TblQuizstarquestiontimers { get; set; }
        
        //public virtual DbSet<TblWordlibrary> TblWordlibraries { get; set; }
        //public virtual DbSet<TempWinner> TempWinners { get; set; }
        //public virtual DbSet<Testtable> Testtables { get; set; }
        //public virtual DbSet<Webhooksubscriptiondatasv3> Webhooksubscriptiondatasv3s { get; set; }
    }
}
