using Infrastructure.Helpers.Models.GameHubDB.Entity;
using Infrastructure.Helpers.Models.GameHubDB.ResponseModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.DataContext;

public partial class GameHubDbContext : DbContext
{
    public GameHubDbContext()
    {
    }

    public GameHubDbContext(DbContextOptions<GameHubDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AccountsMediaplacementtype> AccountsMediaplacementtypes { get; set; }

    public virtual DbSet<AccountsMedium> AccountsMedia { get; set; }

    public virtual DbSet<AccountsUserprofile> AccountsUserprofiles { get; set; }

    public virtual DbSet<AnalyticsEndpointrequestlog> AnalyticsEndpointrequestlogs { get; set; }

    public virtual DbSet<AnalyticsRequestsourcelog> AnalyticsRequestsourcelogs { get; set; }

    public virtual DbSet<AuthGroup> AuthGroups { get; set; }

    public virtual DbSet<AuthGroupPermission> AuthGroupPermissions { get; set; }

    public virtual DbSet<AuthPermission> AuthPermissions { get; set; }

    public virtual DbSet<AuthUser> AuthUsers { get; set; }

    public virtual DbSet<AuthUserGroup> AuthUserGroups { get; set; }

    public virtual DbSet<AuthUserUserPermission> AuthUserUserPermissions { get; set; }

    public virtual DbSet<AuthtokenToken> AuthtokenTokens { get; set; }

    public virtual DbSet<B2cB2cpayout> B2cB2cpayouts { get; set; }

    public virtual DbSet<B2cB2ctoken> B2cB2ctokens { get; set; }

    public virtual DbSet<B2cIntrapayout> B2cIntrapayouts { get; set; }

    public virtual DbSet<CampaignAdnetwork> CampaignAdnetworks { get; set; }

    public virtual DbSet<CampaignCampaign> CampaignCampaigns { get; set; }

    public virtual DbSet<CampaignCampaigntype> CampaignCampaigntypes { get; set; }

    public virtual DbSet<DjangoAdminLog> DjangoAdminLogs { get; set; }

    public virtual DbSet<DjangoContentType> DjangoContentTypes { get; set; }

    public virtual DbSet<DjangoMigration> DjangoMigrations { get; set; }

    public virtual DbSet<DjangoSession> DjangoSessions { get; set; }

    public virtual DbSet<GameSchedule> GameSchedules { get; set; }

    public virtual DbSet<GamesCategory> GamesCategories { get; set; }

    public virtual DbSet<GamesGame> GamesGames { get; set; }

    public virtual DbSet<GamesGamesCategory> GamesGamesCategories { get; set; }

    public virtual DbSet<Oauth2ProviderAccesstoken> Oauth2ProviderAccesstokens { get; set; }

    public virtual DbSet<Oauth2ProviderApplication> Oauth2ProviderApplications { get; set; }

    public virtual DbSet<Oauth2ProviderIdtoken> Oauth2ProviderIdtokens { get; set; }

    public virtual DbSet<Oauth2ProviderRefreshtoken> Oauth2ProviderRefreshtokens { get; set; }

    public virtual DbSet<QuizQuestionsModel> QuizQuestionsModels { get; set; }

    public virtual DbSet<QuizSchedule> QuizSchedules { get; set; }

    public virtual DbSet<QuizScheduleSpecial> QuizScheduleSpecials { get; set; }

    public virtual DbSet<ReportActivitylog> ReportActivitylogs { get; set; }

    public virtual DbSet<ReportFollowuplog> ReportFollowuplogs { get; set; }

    public virtual DbSet<ReportRevenuereport> ReportRevenuereports { get; set; }

    public virtual DbSet<ReportWinner> ReportWinners { get; set; }

    public virtual DbSet<SubscriptionBkashsublist> SubscriptionBkashsublists { get; set; }

    public virtual DbSet<SubscriptionPayment> SubscriptionPayments { get; set; }

    public virtual DbSet<SubscriptionSubscription> SubscriptionSubscriptions { get; set; }

    public virtual DbSet<tbl_all_log> tbl_all_log { get; set; }

    public virtual DbSet<TblGameDataSummary> TblGameDataSummaries { get; set; }

    public virtual DbSet<TblGameDatum> TblGameData { get; set; }

    public virtual DbSet<TblKhelahobebanner> TblKhelahobebanners { get; set; }

    public virtual DbSet<TblKhelahobequizsubscription> TblKhelahobequizsubscriptions { get; set; }

    public virtual DbSet<tbl_terms> tbl_terms { get; set; }

    public virtual DbSet<TblKhelahobeuserinfo> TblKhelahobeuserinfos { get; set; }

    public virtual DbSet<TblQuestioncategory> TblQuestioncategories { get; set; }

    public virtual DbSet<TblQuizanswer> TblQuizanswers { get; set; }

    public virtual DbSet<TblQuizanswerSpecial> TblQuizanswerSpecials { get; set; }

    public virtual DbSet<TblQuizanswersummary> TblQuizanswersummaries { get; set; }

    public virtual DbSet<TblQuizplaycount> TblQuizplaycounts { get; set; }

    public virtual DbSet<TblQuizquestion> TblQuizquestions { get; set; }

    public virtual DbSet<TblQuizspecialsummary> TblQuizspecialsummaries { get; set; }

    public virtual DbSet<TblSubVerifByRequestIdresponse> TblSubVerifByRequestIdresponses { get; set; }

    public virtual DbSet<TblTempsubreqstatus> TblTempsubreqstatuses { get; set; }

    public virtual DbSet<Topup> Topups { get; set; }

    public virtual DbSet<WebhookWebhook> WebhookWebhooks { get; set; }

    public virtual DbSet<WebhookWebhookhourlysummery> WebhookWebhookhourlysummeries { get; set; }


    #region New For Game

    public virtual DbSet<tbl_wordguess> tbl_wordguess { get; set; }

    #endregion

    #region Functions
    public DbSet<sp_getCricketDoodleGameLeaderBoardBasedOnDate> sp_getCricketDoodleGameLeaderBoardBasedOnDate { get; set; }
    public DbSet<sp_getQuizLeaderBoardBasedOnDate> sp_getQuizLeaderBoardBasedOnDate { get; set; }
    #endregion

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Name=ConnectionStrings:GameHubDb");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccountsMediaplacementtype>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("accounts_mediaplacementtype_pkey");

            entity.ToTable("accounts_mediaplacementtype");

            entity.HasIndex(e => e.CreatedById, "accounts_mediaplacem_created_by_id_4d6ddc6e_fk_auth_user");

            entity.HasIndex(e => e.UpdatedById, "accounts_mediaplacem_updated_by_id_d1c462e8_fk_auth_user");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedById).HasColumnName("created_by_id");
            entity.Property(e => e.Details).HasColumnName("details");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("name");
            entity.Property(e => e.Placement)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("placement");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedById).HasColumnName("updated_by_id");

            entity.HasOne(d => d.CreatedBy).WithMany(p => p.AccountsMediaplacementtypeCreatedBies)
                .HasForeignKey(d => d.CreatedById)
                .HasConstraintName("accounts_mediaplacementtype_created_by_fk");

            entity.HasOne(d => d.UpdatedBy).WithMany(p => p.AccountsMediaplacementtypeUpdatedBies)
                .HasForeignKey(d => d.UpdatedById)
                .HasConstraintName("accounts_mediaplacementtype_updated_by_fk");
        });

        modelBuilder.Entity<AccountsMedium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("accounts_media_pkey");

            entity.ToTable("accounts_media");

            entity.HasIndex(e => e.MediaPlacementTypeId, "accounts_media_media_placement_type_384ed671_fk_accounts_");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ClickUrl)
                .HasMaxLength(200)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("click_url");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Image)
                .HasMaxLength(100)
                .HasColumnName("image");
            entity.Property(e => e.MediaPlacementTypeId).HasColumnName("media_placement_type_id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("name");
            entity.Property(e => e.Priority).HasColumnName("priority");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.MediaPlacementType).WithMany(p => p.AccountsMedia)
                .HasForeignKey(d => d.MediaPlacementTypeId)
                .HasConstraintName("accounts_media_media_placement_type_fk");
        });

        modelBuilder.Entity<AccountsUserprofile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("accounts_userprofile_pkey");

            entity.ToTable("accounts_userprofile");

            entity.HasIndex(e => e.UserId, "accounts_userprofile_user_id_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.RToken).HasColumnName("r_token");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithOne(p => p.AccountsUserprofile)
                .HasForeignKey<AccountsUserprofile>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("accounts_userprofile_user_id_fk");
        });

        modelBuilder.Entity<AnalyticsEndpointrequestlog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("analytics_endpointrequestlog_pkey");

            entity.ToTable("analytics_endpointrequestlog");

            entity.HasIndex(e => e.Hour, "analytics_e_hour_e4073b_idx");

            entity.HasIndex(e => new { e.Path, e.Method, e.Hour }, "analytics_endpointrequestlog_path_method_hour_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Count).HasColumnName("count");
            entity.Property(e => e.Hour)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("hour");
            entity.Property(e => e.Method)
                .HasMaxLength(10)
                .HasColumnName("method");
            entity.Property(e => e.Path)
                .HasMaxLength(255)
                .HasColumnName("path");
        });

        modelBuilder.Entity<AnalyticsRequestsourcelog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("analytics_requestsourcelog_pkey");

            entity.ToTable("analytics_requestsourcelog");

            entity.HasIndex(e => new { e.Path, e.Method, e.Hour }, "analytics_requestsourcelog_path_method_hour_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Count).HasColumnName("count");
            entity.Property(e => e.Hour)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("hour");
            entity.Property(e => e.LastIp)
                .HasMaxLength(39)
                .HasDefaultValueSql("NULL::bpchar")
                .IsFixedLength()
                .HasColumnName("last_ip");
            entity.Property(e => e.LastOrigin)
                .HasMaxLength(255)
                .HasColumnName("last_origin");
            entity.Property(e => e.LastUserAgent).HasColumnName("last_user_agent");
            entity.Property(e => e.Method)
                .HasMaxLength(10)
                .HasColumnName("method");
            entity.Property(e => e.Path)
                .HasMaxLength(255)
                .HasColumnName("path");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<AuthGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("auth_group_pkey");

            entity.ToTable("auth_group");

            entity.HasIndex(e => e.Name, "auth_group_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
        });

        modelBuilder.Entity<AuthGroupPermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("auth_group_permissions_pkey");

            entity.ToTable("auth_group_permissions");

            entity.HasIndex(e => e.PermissionId, "auth_group_permissio_permission_id_84c5c92e_fk_auth_perm");

            entity.HasIndex(e => new { e.GroupId, e.PermissionId }, "auth_group_permissions_group_id_permission_id_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.GroupId).HasColumnName("group_id");
            entity.Property(e => e.PermissionId).HasColumnName("permission_id");

            entity.HasOne(d => d.Group).WithMany(p => p.AuthGroupPermissions)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("auth_group_permissions_group_id_fk");

            entity.HasOne(d => d.Permission).WithMany(p => p.AuthGroupPermissions)
                .HasForeignKey(d => d.PermissionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("auth_group_permissions_permission_id_fk");
        });

        modelBuilder.Entity<AuthPermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("auth_permission_pkey");

            entity.ToTable("auth_permission");

            entity.HasIndex(e => new { e.ContentTypeId, e.Codename }, "auth_permission_content_type_id_codename_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Codename)
                .HasMaxLength(100)
                .HasColumnName("codename");
            entity.Property(e => e.ContentTypeId).HasColumnName("content_type_id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");

            entity.HasOne(d => d.ContentType).WithMany(p => p.AuthPermissions)
                .HasForeignKey(d => d.ContentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("auth_permission_content_type_id_fk");
        });

        modelBuilder.Entity<AuthUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("auth_user_pkey");

            entity.ToTable("auth_user");

            entity.HasIndex(e => e.Username, "auth_user_username_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateJoined)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("date_joined");
            entity.Property(e => e.Email)
                .HasMaxLength(254)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(150)
                .HasColumnName("first_name");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.IsStaff).HasColumnName("is_staff");
            entity.Property(e => e.IsSuperuser).HasColumnName("is_superuser");
            entity.Property(e => e.LastLogin)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("last_login");
            entity.Property(e => e.LastName)
                .HasMaxLength(150)
                .HasColumnName("last_name");
            entity.Property(e => e.Password)
                .HasMaxLength(128)
                .HasColumnName("password");
            entity.Property(e => e.Username)
                .HasMaxLength(150)
                .HasColumnName("username");
        });

        modelBuilder.Entity<AuthUserGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("auth_user_groups_pkey");

            entity.ToTable("auth_user_groups");

            entity.HasIndex(e => e.GroupId, "auth_user_groups_group_id_97559544_fk_auth_group_id");

            entity.HasIndex(e => new { e.UserId, e.GroupId }, "auth_user_groups_user_id_group_id_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.GroupId).HasColumnName("group_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Group).WithMany(p => p.AuthUserGroups)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("auth_user_groups_group_id_fk");

            entity.HasOne(d => d.User).WithMany(p => p.AuthUserGroups)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("auth_user_groups_user_id_fk");
        });

        modelBuilder.Entity<AuthUserUserPermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("auth_user_user_permissions_pkey");

            entity.ToTable("auth_user_user_permissions");

            entity.HasIndex(e => e.PermissionId, "auth_user_user_permi_permission_id_1fbb5f2c_fk_auth_perm");

            entity.HasIndex(e => new { e.UserId, e.PermissionId }, "auth_user_user_permissions_user_id_permission_id_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PermissionId).HasColumnName("permission_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Permission).WithMany(p => p.AuthUserUserPermissions)
                .HasForeignKey(d => d.PermissionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("auth_user_user_permissions_permission_id_fk");

            entity.HasOne(d => d.User).WithMany(p => p.AuthUserUserPermissions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("auth_user_user_permissions_user_id_fk");
        });

        modelBuilder.Entity<AuthtokenToken>(entity =>
        {
            entity.HasKey(e => e.Key).HasName("authtoken_token_pkey");

            entity.ToTable("authtoken_token");

            entity.HasIndex(e => e.UserId, "authtoken_token_user_id_key").IsUnique();

            entity.Property(e => e.Key)
                .HasMaxLength(40)
                .HasColumnName("key");
            entity.Property(e => e.Created)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithOne(p => p.AuthtokenToken)
                .HasForeignKey<AuthtokenToken>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("authtoken_token_user_id_35299eff_fk");
        });

        modelBuilder.Entity<B2cB2cpayout>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("b2c_b2cpayout_pkey");

            entity.ToTable("b2c_b2cpayout");

            entity.HasIndex(e => e.TrxId, "b2c_b2cpayout_trxID_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.B2cFee)
                .HasPrecision(10, 2)
                .HasColumnName("b2cFee");
            entity.Property(e => e.CompletedTime)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("completedTime");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasColumnName("currency");
            entity.Property(e => e.MerchantInvoiceNumber)
                .HasMaxLength(50)
                .HasColumnName("merchantInvoiceNumber");
            entity.Property(e => e.PayoutId)
                .HasMaxLength(255)
                .HasColumnName("payoutID");
            entity.Property(e => e.PayoutType)
                .HasMaxLength(10)
                .HasColumnName("payoutType");
            entity.Property(e => e.ReceiverMsisdn)
                .HasMaxLength(20)
                .HasColumnName("receiverMSISDN");
            entity.Property(e => e.SenderMsisdn)
                .HasMaxLength(20)
                .HasColumnName("senderMSISDN");
            entity.Property(e => e.TransactionReference)
                .HasMaxLength(100)
                .HasColumnName("transactionReference");
            entity.Property(e => e.TransactionStatus)
                .HasMaxLength(20)
                .HasColumnName("transactionStatus");
            entity.Property(e => e.TrxId)
                .HasMaxLength(50)
                .HasColumnName("trxID");
        });

        modelBuilder.Entity<B2cB2ctoken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("b2c_b2ctoken_pkey");

            entity.ToTable("b2c_b2ctoken");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.ExpiresAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("expires_at");
            entity.Property(e => e.ExpiresIn).HasColumnName("expires_in");
            entity.Property(e => e.IdToken).HasColumnName("id_token");
            entity.Property(e => e.RefreshToken).HasColumnName("refresh_token");
            entity.Property(e => e.StatusCode)
                .HasMaxLength(10)
                .HasColumnName("statusCode");
            entity.Property(e => e.StatusMessage)
                .HasMaxLength(100)
                .HasColumnName("statusMessage");
            entity.Property(e => e.TokenType)
                .HasMaxLength(20)
                .HasColumnName("token_type");
        });

        modelBuilder.Entity<B2cIntrapayout>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("b2c_intrapayout_pkey");

            entity.ToTable("b2c_intrapayout");

            entity.HasIndex(e => e.TrxId, "b2c_intrapayout_trxID_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasPrecision(12, 2)
                .HasColumnName("amount");
            entity.Property(e => e.CompletedTime)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("completedTime");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasColumnName("currency");
            entity.Property(e => e.PayoutId)
                .HasMaxLength(255)
                .HasColumnName("payoutID");
            entity.Property(e => e.PayoutType)
                .HasMaxLength(10)
                .HasColumnName("payoutType");
            entity.Property(e => e.TransactionReference)
                .HasMaxLength(100)
                .HasColumnName("transactionReference");
            entity.Property(e => e.TransactionStatus)
                .HasMaxLength(20)
                .HasColumnName("transactionStatus");
            entity.Property(e => e.TransferType)
                .HasMaxLength(50)
                .HasColumnName("transferType");
            entity.Property(e => e.TrxId)
                .HasMaxLength(50)
                .HasColumnName("trxID");
        });

        modelBuilder.Entity<CampaignAdnetwork>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("campaign_adnetwork_pkey");

            entity.ToTable("campaign_adnetwork");

            entity.HasIndex(e => e.Name, "campaign_adnetwork_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ClickIdName)
                .HasMaxLength(50)
                .HasColumnName("click_id_name");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.DeletedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("deleted_at");
            entity.Property(e => e.Description)
                .HasMaxLength(200)
                .HasColumnName("description");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.PassbackUrl)
                .HasMaxLength(200)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("passback_url");
            entity.Property(e => e.PostbackStatus).HasColumnName("postback_status");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<CampaignCampaign>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("campaign_campaign_pkey");

            entity.ToTable("campaign_campaign");

            entity.HasIndex(e => e.CampaignPageId, "campaign_campaign_campaign_page_id_9c912aff_fk_campaign_");

            entity.HasIndex(e => e.Name, "campaign_campaign_name_key").IsUnique();

            entity.HasIndex(e => e.VendorId, "campaign_campaign_vendor_id_10828f6b_fk_campaign_adnetwork_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CampaignIdType)
                .HasMaxLength(200)
                .HasColumnName("campaign_id_type");
            entity.Property(e => e.CampaignPageId).HasColumnName("campaign_page_id");
            entity.Property(e => e.CampaignType)
                .HasMaxLength(200)
                .HasColumnName("campaign_type");
            entity.Property(e => e.ConversionCount).HasColumnName("conversion_count");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.DeletedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("deleted_at");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.Payout).HasColumnName("payout");
            entity.Property(e => e.Service)
                .HasMaxLength(200)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("service");
            entity.Property(e => e.Status)
                .HasMaxLength(200)
                .HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.Url)
                .HasMaxLength(200)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("url");
            entity.Property(e => e.VendorId).HasColumnName("vendor_id");

            entity.HasOne(d => d.CampaignPage).WithMany(p => p.CampaignCampaigns)
                .HasForeignKey(d => d.CampaignPageId)
                .HasConstraintName("campaign_campaign_campaign_page_id_fk");

            entity.HasOne(d => d.Vendor).WithMany(p => p.CampaignCampaigns)
                .HasForeignKey(d => d.VendorId)
                .HasConstraintName("campaign_campaign_vendor_id_fk");
        });

        modelBuilder.Entity<CampaignCampaigntype>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("campaign_campaigntype_pkey");

            entity.ToTable("campaign_campaigntype");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.DeletedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("deleted_at");
            entity.Property(e => e.Image)
                .HasMaxLength(100)
                .HasColumnName("image");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Page)
                .HasMaxLength(255)
                .HasColumnName("page");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<DjangoAdminLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("django_admin_log_pkey");

            entity.ToTable("django_admin_log");

            entity.HasIndex(e => e.ContentTypeId, "django_admin_log_content_type_id_c4bce8eb_fk_django_co");

            entity.HasIndex(e => e.UserId, "django_admin_log_user_id_c564eba6_fk_auth_user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActionFlag).HasColumnName("action_flag");
            entity.Property(e => e.ActionTime)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("action_time");
            entity.Property(e => e.ChangeMessage).HasColumnName("change_message");
            entity.Property(e => e.ContentTypeId).HasColumnName("content_type_id");
            entity.Property(e => e.ObjectId).HasColumnName("object_id");
            entity.Property(e => e.ObjectRepr)
                .HasMaxLength(200)
                .HasColumnName("object_repr");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.ContentType).WithMany(p => p.DjangoAdminLogs)
                .HasForeignKey(d => d.ContentTypeId)
                .HasConstraintName("django_admin_log_content_type_id_fk");

            entity.HasOne(d => d.User).WithMany(p => p.DjangoAdminLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("django_admin_log_user_id_fk");
        });

        modelBuilder.Entity<DjangoContentType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("django_content_type_pkey");

            entity.ToTable("django_content_type");

            entity.HasIndex(e => new { e.AppLabel, e.Model }, "django_content_type_app_label_model_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AppLabel)
                .HasMaxLength(100)
                .HasColumnName("app_label");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .HasColumnName("model");
        });

        modelBuilder.Entity<DjangoMigration>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("django_migrations_pkey");

            entity.ToTable("django_migrations");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.App)
                .HasMaxLength(255)
                .HasColumnName("app");
            entity.Property(e => e.Applied)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("applied");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<DjangoSession>(entity =>
        {
            entity.HasKey(e => e.SessionKey).HasName("django_session_pkey");

            entity.ToTable("django_session");

            entity.HasIndex(e => e.ExpireDate, "django_session_expire_date_a5c62663");

            entity.Property(e => e.SessionKey)
                .HasMaxLength(40)
                .HasColumnName("session_key");
            entity.Property(e => e.ExpireDate)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("expire_date");
            entity.Property(e => e.SessionData).HasColumnName("session_data");
        });

        modelBuilder.Entity<GameSchedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("GameSchedule_pkey");

            entity.ToTable("GameSchedule");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.LastExecutedDate).HasColumnName("last_executed_date");
            entity.Property(e => e.Msisdn)
                .HasMaxLength(20)
                .HasColumnName("msisdn");
            entity.Property(e => e.RunTime).HasColumnName("run_time");
        });

        modelBuilder.Entity<GamesCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("games_category_pkey");

            entity.ToTable("games_category");

            entity.HasIndex(e => e.CreatedById, "games_category_created_by_id_995fcf51_fk_auth_user_id");

            entity.HasIndex(e => e.UpdatedById, "games_category_updated_by_id_b3c38c60_fk_auth_user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedById).HasColumnName("created_by_id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Slug)
                .HasMaxLength(255)
                .HasColumnName("slug");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedById).HasColumnName("updated_by_id");

            entity.HasOne(d => d.CreatedBy).WithMany(p => p.GamesCategoryCreatedBies)
                .HasForeignKey(d => d.CreatedById)
                .HasConstraintName("games_category_created_by_id_fk");

            entity.HasOne(d => d.UpdatedBy).WithMany(p => p.GamesCategoryUpdatedBies)
                .HasForeignKey(d => d.UpdatedById)
                .HasConstraintName("games_category_updated_by_id_fk");
        });

        modelBuilder.Entity<GamesGame>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("games_games_pkey");

            entity.ToTable("games_games");

            entity.HasIndex(e => e.CreatedById, "games_games_created_by_id_a426b013_fk_auth_user_id");

            entity.HasIndex(e => e.UpdatedById, "games_games_updated_by_id_f873b0f3_fk_auth_user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedById).HasColumnName("created_by_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Downvote).HasColumnName("downvote");
            entity.Property(e => e.Height).HasColumnName("height");
            entity.Property(e => e.HotGames).HasColumnName("hot_games");
            entity.Property(e => e.Instructions).HasColumnName("instructions");
            entity.Property(e => e.IsFeatured).HasColumnName("is_featured");
            entity.Property(e => e.Slug)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("slug");
            entity.Property(e => e.Source)
                .HasMaxLength(100)
                .HasColumnName("source");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Tags)
                .HasMaxLength(255)
                .HasColumnName("tags");
            entity.Property(e => e.Thumb1).HasColumnName("thumb_1");
            entity.Property(e => e.Thumb2).HasColumnName("thumb_2");
            entity.Property(e => e.Title)
                .HasMaxLength(255)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedById).HasColumnName("updated_by_id");
            entity.Property(e => e.Upvote).HasColumnName("upvote");
            entity.Property(e => e.Url).HasColumnName("url");
            entity.Property(e => e.Views).HasColumnName("views");
            entity.Property(e => e.Width).HasColumnName("width");

            entity.HasOne(d => d.CreatedBy).WithMany(p => p.GamesGameCreatedBies)
                .HasForeignKey(d => d.CreatedById)
                .HasConstraintName("games_games_created_by_id_fk");

            entity.HasOne(d => d.UpdatedBy).WithMany(p => p.GamesGameUpdatedBies)
                .HasForeignKey(d => d.UpdatedById)
                .HasConstraintName("games_games_updated_by_id_fk");
        });

        modelBuilder.Entity<GamesGamesCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("games_games_category_pkey");

            entity.ToTable("games_games_category");

            entity.HasIndex(e => e.CategoryId, "games_games_category_category_id_0b4fa427_fk_games_category_id");

            entity.HasIndex(e => new { e.GamesId, e.CategoryId }, "games_games_category_games_id_category_id_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.GamesId).HasColumnName("games_id");

            entity.HasOne(d => d.Category).WithMany(p => p.GamesGamesCategories)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("games_games_category_category_id_fk");

            entity.HasOne(d => d.Games).WithMany(p => p.GamesGamesCategories)
                .HasForeignKey(d => d.GamesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("games_games_category_games_id_fk");
        });

        modelBuilder.Entity<Oauth2ProviderAccesstoken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("oauth2_provider_accesstoken_pkey");

            entity.ToTable("oauth2_provider_accesstoken");

            entity.HasIndex(e => e.ApplicationId, "oauth2_provider_acce_application_id_b22886e1_fk_oauth2_pr");

            entity.HasIndex(e => e.IdTokenId, "oauth2_provider_accesstoken_id_token_id_key").IsUnique();

            entity.HasIndex(e => e.SourceRefreshTokenId, "oauth2_provider_accesstoken_source_refresh_token_id_key").IsUnique();

            entity.HasIndex(e => e.TokenChecksum, "oauth2_provider_accesstoken_token_checksum_key").IsUnique();

            entity.HasIndex(e => e.UserId, "oauth2_provider_accesstoken_user_id_6e4c9a65_fk_auth_user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ApplicationId).HasColumnName("application_id");
            entity.Property(e => e.Created)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created");
            entity.Property(e => e.Expires)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("expires");
            entity.Property(e => e.IdTokenId).HasColumnName("id_token_id");
            entity.Property(e => e.Scope).HasColumnName("scope");
            entity.Property(e => e.SourceRefreshTokenId).HasColumnName("source_refresh_token_id");
            entity.Property(e => e.Token).HasColumnName("token");
            entity.Property(e => e.TokenChecksum)
                .HasMaxLength(64)
                .HasColumnName("token_checksum");
            entity.Property(e => e.Updated)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Application).WithMany(p => p.Oauth2ProviderAccesstokens)
                .HasForeignKey(d => d.ApplicationId)
                .HasConstraintName("oauth2_provider_accesstoken_application_id_fk");

            entity.HasOne(d => d.IdToken).WithOne(p => p.Oauth2ProviderAccesstoken)
                .HasForeignKey<Oauth2ProviderAccesstoken>(d => d.IdTokenId)
                .HasConstraintName("oauth2_provider_accesstoken_id_token_id_fk");

            entity.HasOne(d => d.User).WithMany(p => p.Oauth2ProviderAccesstokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("oauth2_provider_accesstoken_user_id_fk");
        });

        modelBuilder.Entity<Oauth2ProviderApplication>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("oauth2_provider_application_pkey");

            entity.ToTable("oauth2_provider_application");

            entity.HasIndex(e => e.ClientId, "oauth2_provider_application_client_id_key").IsUnique();

            entity.HasIndex(e => e.ClientSecret, "oauth2_provider_application_client_secret_53133678");

            entity.HasIndex(e => e.UserId, "oauth2_provider_application_user_id_79829054_fk_auth_user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Algorithm)
                .HasMaxLength(5)
                .HasColumnName("algorithm");
            entity.Property(e => e.AllowedOrigins).HasColumnName("allowed_origins");
            entity.Property(e => e.AuthorizationGrantType)
                .HasMaxLength(32)
                .HasColumnName("authorization_grant_type");
            entity.Property(e => e.ClientId)
                .HasMaxLength(100)
                .HasColumnName("client_id");
            entity.Property(e => e.ClientSecret)
                .HasMaxLength(255)
                .HasColumnName("client_secret");
            entity.Property(e => e.ClientType)
                .HasMaxLength(32)
                .HasColumnName("client_type");
            entity.Property(e => e.Created)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created");
            entity.Property(e => e.HashClientSecret).HasColumnName("hash_client_secret");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.PostLogoutRedirectUris).HasColumnName("post_logout_redirect_uris");
            entity.Property(e => e.RedirectUris).HasColumnName("redirect_uris");
            entity.Property(e => e.SkipAuthorization).HasColumnName("skip_authorization");
            entity.Property(e => e.Updated)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Oauth2ProviderApplications)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("oauth2_provider_application_user_id_fk");
        });

        modelBuilder.Entity<Oauth2ProviderIdtoken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("oauth2_provider_idtoken_pkey");

            entity.ToTable("oauth2_provider_idtoken");

            entity.HasIndex(e => e.ApplicationId, "oauth2_provider_idto_application_id_08c5ff4f_fk_oauth2_pr");

            entity.HasIndex(e => e.Jti, "oauth2_provider_idtoken_jti_key").IsUnique();

            entity.HasIndex(e => e.UserId, "oauth2_provider_idtoken_user_id_dd512b59_fk_auth_user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ApplicationId).HasColumnName("application_id");
            entity.Property(e => e.Created)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created");
            entity.Property(e => e.Expires)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("expires");
            entity.Property(e => e.Jti)
                .HasMaxLength(32)
                .IsFixedLength()
                .HasColumnName("jti");
            entity.Property(e => e.Scope).HasColumnName("scope");
            entity.Property(e => e.Updated)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Application).WithMany(p => p.Oauth2ProviderIdtokens)
                .HasForeignKey(d => d.ApplicationId)
                .HasConstraintName("oauth2_provider_idtoken_application_id_fk");

            entity.HasOne(d => d.User).WithMany(p => p.Oauth2ProviderIdtokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("oauth2_provider_idtoken_user_id_fk");
        });

        modelBuilder.Entity<Oauth2ProviderRefreshtoken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("oauth2_provider_refreshtoken_pkey");

            entity.ToTable("oauth2_provider_refreshtoken");

            entity.HasIndex(e => e.ApplicationId, "oauth2_provider_refr_application_id_2d1c311b_fk_oauth2_pr");

            entity.HasIndex(e => e.AccessTokenId, "oauth2_provider_refreshtoken_access_token_id_key").IsUnique();

            entity.HasIndex(e => new { e.Token, e.Revoked }, "oauth2_provider_refreshtoken_token_revoked_key").IsUnique();

            entity.HasIndex(e => e.UserId, "oauth2_provider_refreshtoken_user_id_da837fce_fk_auth_user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AccessTokenId).HasColumnName("access_token_id");
            entity.Property(e => e.ApplicationId).HasColumnName("application_id");
            entity.Property(e => e.Created)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created");
            entity.Property(e => e.Revoked)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("revoked");
            entity.Property(e => e.Token)
                .HasMaxLength(255)
                .HasColumnName("token");
            entity.Property(e => e.TokenFamily)
                .HasMaxLength(32)
                .HasDefaultValueSql("NULL::bpchar")
                .IsFixedLength()
                .HasColumnName("token_family");
            entity.Property(e => e.Updated)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.AccessToken).WithOne(p => p.Oauth2ProviderRefreshtoken)
                .HasForeignKey<Oauth2ProviderRefreshtoken>(d => d.AccessTokenId)
                .HasConstraintName("oauth2_provider_refreshtoken_access_token_id_fk");

            entity.HasOne(d => d.Application).WithMany(p => p.Oauth2ProviderRefreshtokens)
                .HasForeignKey(d => d.ApplicationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("oauth2_provider_refreshtoken_application_id_fk");

            entity.HasOne(d => d.User).WithMany(p => p.Oauth2ProviderRefreshtokens)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("oauth2_provider_refreshtoken_user_id_fk");
        });

        modelBuilder.Entity<QuizQuestionsModel>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("quizQuestionsModels");

            entity.Property(e => e.Category).HasColumnName("category");
            entity.Property(e => e.Level).HasColumnName("LEVEL");
            entity.Property(e => e.TimeStamp)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone");
        });

        modelBuilder.Entity<QuizSchedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("QuizSchedule_pkey");

            entity.ToTable("QuizSchedule");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.LastExecutedDate).HasColumnName("last_executed_date");
            entity.Property(e => e.Msisdn)
                .HasMaxLength(20)
                .HasColumnName("msisdn");
            entity.Property(e => e.RunTime).HasColumnName("run_time");
        });

        modelBuilder.Entity<QuizScheduleSpecial>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("QuizSchedule_special_pkey");

            entity.ToTable("QuizSchedule_special");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.LastExecutedDate).HasColumnName("last_executed_date");
            entity.Property(e => e.Msisdn)
                .HasMaxLength(20)
                .HasColumnName("msisdn");
            entity.Property(e => e.RunTime).HasColumnName("run_time");
        });

        modelBuilder.Entity<ReportActivitylog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("report_activitylog_pkey");

            entity.ToTable("report_activitylog");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Cid).HasColumnName("cid");
            entity.Property(e => e.Company).HasColumnName("company");
            entity.Property(e => e.Count).HasColumnName("count");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Ip)
                .HasMaxLength(39)
                .HasDefaultValueSql("NULL::bpchar")
                .IsFixedLength()
                .HasColumnName("ip");
            entity.Property(e => e.Msisdn).HasColumnName("msisdn");
            entity.Property(e => e.PageName).HasColumnName("page_name");
            entity.Property(e => e.SourceUrl)
                .HasMaxLength(200)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("source_url");
            entity.Property(e => e.Useragent).HasColumnName("useragent");
        });

        modelBuilder.Entity<ReportFollowuplog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("report_followuplog_pkey");

            entity.ToTable("report_followuplog");

            entity.HasIndex(e => e.WinnerId, "report_followuplog_winner_id_a78fa6c8_fk_report_winner_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.IsPrizeGiven).HasColumnName("isPrizeGiven");
            entity.Property(e => e.Message).HasColumnName("message");
            entity.Property(e => e.PrizeDetails).HasColumnName("prizeDetails");
            entity.Property(e => e.PrizeGivenDate).HasColumnName("prizeGivenDate");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.WinnerId).HasColumnName("winner_id");

            entity.HasOne(d => d.Winner).WithMany(p => p.ReportFollowuplogs)
                .HasForeignKey(d => d.WinnerId)
                .HasConstraintName("report_followuplog_winner_id_fk");
        });

        modelBuilder.Entity<ReportRevenuereport>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("report_revenuereport_pkey");

            entity.ToTable("report_revenuereport");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Portal)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying");
        });

        modelBuilder.Entity<ReportWinner>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("report_winner_pkey");

            entity.ToTable("report_winner");

            entity.HasIndex(e => e.UserId, "report_winner_user_id_b2c1b610_fk_auth_user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.IsPrizeGiven).HasColumnName("isPrizeGiven");
            entity.Property(e => e.Msisdn).HasColumnName("msisdn");
            entity.Property(e => e.PrizeAmount).HasColumnName("prizeAmount");
            entity.Property(e => e.PrizeDetails).HasColumnName("prizeDetails");
            entity.Property(e => e.PrizeGivenDate).HasColumnName("prizeGivenDate");
            entity.Property(e => e.RoundNumber).HasColumnName("round_number");
            entity.Property(e => e.Score).HasColumnName("score");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.TimeTaken).HasColumnName("time_taken");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Winner).HasColumnName("winner");

            entity.HasOne(d => d.User).WithMany(p => p.ReportWinners)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("report_winner_user_id_fk");
        });

        modelBuilder.Entity<SubscriptionBkashsublist>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("subscription_bkashsublist_pkey");

            entity.ToTable("subscription_bkashsublist");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("amount");
            entity.Property(e => e.CancelledBy)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("cancelledBy");
            entity.Property(e => e.CancelledTime)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("cancelledTime");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiryDate");
            entity.Property(e => e.ExtraParams)
                .HasColumnType("jsonb")
                .HasColumnName("extraParams");
            entity.Property(e => e.Frequency)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("frequency");
            entity.Property(e => e.MerchantId)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("merchantId");
            entity.Property(e => e.MerchantShortCode)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("merchantShortCode");
            entity.Property(e => e.Payer)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("payer");
            entity.Property(e => e.ServiceId)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("serviceId");
            entity.Property(e => e.StartDate).HasColumnName("startDate");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("status");
            entity.Property(e => e.SubscriptionId).HasColumnName("SubscriptionID");
            entity.Property(e => e.SubscriptionRequestId)
                .HasMaxLength(100)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("subscriptionRequestId");
        });

        modelBuilder.Entity<SubscriptionPayment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("subscription_payments_pkey");

            entity.ToTable("subscription_payments");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("currency");
            entity.Property(e => e.Intent)
                .HasMaxLength(10)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("intent");
            entity.Property(e => e.MerchantInvoice)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("merchantInvoice");
            entity.Property(e => e.MerchantInvoiceNumber)
                .HasMaxLength(50)
                .HasColumnName("merchantInvoiceNumber");
            entity.Property(e => e.Mode).HasColumnName("mode");
            entity.Property(e => e.PayerReference)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("payerReference");
            entity.Property(e => e.PaymentCreateTime)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("paymentCreateTime");
            entity.Property(e => e.PaymentExecuteTime)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("paymentExecuteTime");
            entity.Property(e => e.PaymentId)
                .HasMaxLength(50)
                .HasColumnName("paymentID");
            entity.Property(e => e.StatusCode)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("statusCode");
            entity.Property(e => e.StatusMessage)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("statusMessage");
            entity.Property(e => e.TransactionStatus)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("transactionStatus");
            entity.Property(e => e.TrxId)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("trxID");
            entity.Property(e => e.VerificationStatus)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("verificationStatus");
        });

        modelBuilder.Entity<SubscriptionSubscription>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("subscription_subscriptions_pkey");

            entity.ToTable("subscription_subscriptions");

            entity.HasIndex(e => e.CampaignId, "subscription_subscri_campaign_id_0b759b72_fk_campaign_");

            entity.HasIndex(e => e.UserId, "subscription_subscriptions_user_id_2ecc3ef6_fk_auth_user_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Active).HasColumnName("active");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.AmountQueryUrl)
                .HasMaxLength(100)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("amountQueryUrl");
            entity.Property(e => e.CampaignId).HasColumnName("campaign_id");
            entity.Property(e => e.CampaignUrl)
                .HasMaxLength(200)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("campaign_url");
            entity.Property(e => e.CancelledBy)
                .HasMaxLength(100)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("cancelledBy");
            entity.Property(e => e.CancelledTime)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("cancelledTime");
            entity.Property(e => e.ClickId)
                .HasMaxLength(100)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("click_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("createdAt");
            entity.Property(e => e.CreatedAt1)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("currency");
            entity.Property(e => e.Enabled).HasColumnName("enabled");
            entity.Property(e => e.Expired).HasColumnName("expired");
            entity.Property(e => e.ExpiryDate).HasColumnName("expiryDate");
            entity.Property(e => e.ExtraParams)
                .HasColumnType("jsonb")
                .HasColumnName("extraParams");
            entity.Property(e => e.FirstPaymentAmount)
                .HasMaxLength(100)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("firstPaymentAmount");
            entity.Property(e => e.FirstPaymentVerify).HasColumnName("firstPaymentVerify");
            entity.Property(e => e.Frequency)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("frequency");
            entity.Property(e => e.IsPassback).HasColumnName("isPassback");
            entity.Property(e => e.LastPayment).HasColumnName("last_payment");
            entity.Property(e => e.MaxCapAmount)
                .HasMaxLength(100)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("maxCapAmount");
            entity.Property(e => e.MaxCapRequired).HasColumnName("maxCapRequired");
            entity.Property(e => e.MerchantId).HasColumnName("merchantId");
            entity.Property(e => e.ModifiedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("modifiedAt");
            entity.Property(e => e.Msisdn)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("msisdn");
            entity.Property(e => e.NextPayment).HasColumnName("next_payment");
            entity.Property(e => e.NextPaymentDate).HasColumnName("nextPaymentDate");
            entity.Property(e => e.PassbackChecked).HasColumnName("passbackChecked");
            entity.Property(e => e.Payer)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("payer");
            entity.Property(e => e.PayerType)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("payerType");
            entity.Property(e => e.PaymentId).HasColumnName("paymentId");
            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(100)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("paymentStatus");
            entity.Property(e => e.PaymentType)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("paymentType");
            entity.Property(e => e.RequesterId).HasColumnName("requesterId");
            entity.Property(e => e.Rrule)
                .HasMaxLength(100)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("rrule");
            entity.Property(e => e.ServiceId).HasColumnName("serviceId");
            entity.Property(e => e.Source)
                .HasMaxLength(200)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("source");
            entity.Property(e => e.StartDate).HasColumnName("startDate");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("status");
            entity.Property(e => e.SubscriptionId).HasColumnName("SubscriptionID");
            entity.Property(e => e.SubscriptionReference)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("subscriptionReference");
            entity.Property(e => e.SubscriptionRequestId)
                .HasMaxLength(100)
                .HasColumnName("subscriptionRequestId");
            entity.Property(e => e.SubscriptionType)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("subscriptionType");
            entity.Property(e => e.Type)
                .HasMaxLength(30)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("type");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated_at");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Verified).HasColumnName("verified");

            entity.HasOne(d => d.Campaign).WithMany(p => p.SubscriptionSubscriptions)
                .HasForeignKey(d => d.CampaignId)
                .HasConstraintName("subscription_subscriptions_campaign_id_fk");

            entity.HasOne(d => d.User).WithMany(p => p.SubscriptionSubscriptions)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("subscription_subscriptions_user_id_fk");
        });

        modelBuilder.Entity<tbl_all_log>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbl_all_log_pkey");

            entity.ToTable("tbl_all_log");

            entity.Property(e => e.Apn).HasColumnName("APN");
            entity.Property(e => e.CamName).HasColumnName("camName");
            entity.Property(e => e.Ckey).HasColumnName("ckey");
            entity.Property(e => e.DeviceIp).HasColumnName("Device_IP");
            entity.Property(e => e.HsDim).HasColumnName("HS_DIM");
            entity.Property(e => e.HsManufacturer).HasColumnName("HS_MANUFACTURER");
            entity.Property(e => e.HsModel).HasColumnName("HS_MODEL");
            entity.Property(e => e.Msisdn).HasColumnName("MSISDN");
            entity.Property(e => e.Os).HasColumnName("OS");
            entity.Property(e => e.PortalFullnShort).HasColumnName("PORTAL_FULLnSHORT");
            entity.Property(e => e.ServiceRequest).HasColumnName("SERVICE_REQUEST");
            entity.Property(e => e.SourceUrl).HasColumnName("SOURCE_URL");
            entity.Property(e => e.ThemeId).HasColumnName("Theme_id");
            entity.Property(e => e.TimeStamp)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("TIME_STAMP");
            entity.Property(e => e.UaprofileUrl).HasColumnName("UAPROFILE_URL");
        });

        modelBuilder.Entity<TblGameDataSummary>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbl_game_data_summary_pkey");

            entity.ToTable("tbl_game_data_summary");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Duration).HasColumnName("duration");
            entity.Property(e => e.GameName).HasColumnName("gameName");
            entity.Property(e => e.Lastpaymnet)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastpaymnet");
            entity.Property(e => e.Msisdn).HasColumnName("msisdn");
            entity.Property(e => e.PlayDate)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("playDate");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        modelBuilder.Entity<TblGameDatum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbl_game_data_pkey");

            entity.ToTable("tbl_game_data");

            entity.HasIndex(e => new { e.GameName, e.Msisdn }, "idx_game_msisdn");

            entity.HasIndex(e => new { e.GameName, e.PlayDate }, "idx_game_playdate");

            entity.HasIndex(e => e.Score1, "idx_score");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Duration).HasColumnName("duration");
            entity.Property(e => e.GameName).HasColumnName("gameName");
            entity.Property(e => e.Lastpayment)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastpayment");
            entity.Property(e => e.Msisdn).HasColumnName("msisdn");
            entity.Property(e => e.PlayDate)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("playDate");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        modelBuilder.Entity<TblKhelahobebanner>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbl_khelahobebanners_pkey");

            entity.ToTable("tbl_khelahobebanners");

            entity.Property(e => e.TimeStamp)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone");
        });

        modelBuilder.Entity<TblKhelahobequizsubscription>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbl_khelahobequizsubscription_pkey");

            entity.ToTable("tbl_khelahobequizsubscription");

            entity.Property(e => e.DeactivationDate)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone");
            entity.Property(e => e.IsValidate).HasColumnName("isValidate");
            entity.Property(e => e.LastChargeDate)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone");
            entity.Property(e => e.LastLimitDate)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone");
            entity.Property(e => e.Msisdn).HasMaxLength(20);
            entity.Property(e => e.Payer).HasColumnName("payer");
            entity.Property(e => e.ReactivationDate)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone");
            entity.Property(e => e.RegDate)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone");
            entity.Property(e => e.ServiceType).HasColumnName("serviceType");
            entity.Property(e => e.TimeStamp)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone");
        });

        modelBuilder.Entity<tbl_terms>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbl_terms_pkey");

            entity.ToTable("tbl_terms");

            entity.Property(e => e.Pagename).HasColumnName("pagename");
            entity.Property(e => e.TimeStamp)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone");
            entity.Property(e => e.Title).HasColumnName("title");
        });

        modelBuilder.Entity<TblKhelahobeuserinfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbl_khelahobeuserinfo_pkey");

            entity.ToTable("tbl_khelahobeuserinfo");

            entity.HasIndex(e => e.Msisdn, "idx_msisdn");

            entity.Property(e => e.AppInAppTokenTimeStamp)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone");
            entity.Property(e => e.TimeStamp)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone");
        });

        modelBuilder.Entity<TblQuestioncategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbl_questioncategory_pkey");

            entity.ToTable("tbl_questioncategory");

            entity.Property(e => e.Id).HasMaxLength(255);
            entity.Property(e => e.Category).HasColumnName("category");
            entity.Property(e => e.CategoryEng).HasColumnName("category_eng");
            entity.Property(e => e.ImageUrl).HasColumnName("imageUrl");
            entity.Property(e => e.TimeStamp)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone");
        });

        modelBuilder.Entity<TblQuizanswer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbl_quizanswer_pkey");

            entity.ToTable("tbl_quizanswer");

            entity.Property(e => e.Lastpaymnet)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastpaymnet");
            entity.Property(e => e.Qid).HasColumnName("QId");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.TimeStamp)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone");
        });

        modelBuilder.Entity<TblQuizanswerSpecial>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbl_quizanswer_special_pkey");

            entity.ToTable("tbl_quizanswer_special");

            entity.Property(e => e.Lastpaymnet)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastpaymnet");
            entity.Property(e => e.Qid).HasColumnName("QId");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.TimeStamp).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<TblQuizanswersummary>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbl_quizanswersummary_pkey");

            entity.ToTable("tbl_quizanswersummary");

            entity.Property(e => e.Lastpaymnet)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastpaymnet");
            entity.Property(e => e.RightAns).HasColumnName("rightAns");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.TimeStamp)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone");
        });

        modelBuilder.Entity<TblQuizplaycount>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbl_quizplaycount_pkey");

            entity.ToTable("tbl_quizplaycount");

            entity.HasIndex(e => new { e.Msisdn, e.ServiceName, e.TimeStamp }, "ix_quizplaycount_msisdn_service_ts");

            entity.Property(e => e.Msisdn)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying");
            entity.Property(e => e.ServiceName)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying");
            entity.Property(e => e.TimeStamp)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone");
        });

        modelBuilder.Entity<TblQuizquestion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbl_quizquestions_pkey");

            entity.ToTable("tbl_quizquestions");

            entity.Property(e => e.TimeStamp)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone");
        });

        modelBuilder.Entity<TblQuizspecialsummary>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tbl_quizspecialsummary_pkey");

            entity.ToTable("tbl_quizspecialsummary");

            entity.Property(e => e.Lastpaymnet)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("lastpaymnet");
            entity.Property(e => e.RightAns).HasColumnName("rightAns");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.TimeStamp).HasColumnType("timestamp without time zone");
        });

        modelBuilder.Entity<TblSubVerifByRequestIdresponse>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tbl_SubVerifByRequestIDResponse");

            entity.Property(e => e.Active).HasColumnName("active");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.AmountQueryUrl).HasColumnName("amountQueryUrl");
            entity.Property(e => e.CancelledBy).HasColumnName("cancelledBy");
            entity.Property(e => e.CancelledTime).HasColumnName("cancelledTime");
            entity.Property(e => e.CreatedAt)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("createdAt");
            entity.Property(e => e.Currency)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("currency");
            entity.Property(e => e.Enabled).HasColumnName("enabled");
            entity.Property(e => e.ErrorCode)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("errorCode");
            entity.Property(e => e.Expired).HasColumnName("expired");
            entity.Property(e => e.ExpiryDate)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("expiryDate");
            entity.Property(e => e.ExtraParams).HasColumnName("extraParams");
            entity.Property(e => e.FirstPaymentAmount).HasColumnName("firstPaymentAmount");
            entity.Property(e => e.Frequency)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("frequency");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MaxCapAmount).HasColumnName("maxCapAmount");
            entity.Property(e => e.MaxCapRequired).HasColumnName("maxCapRequired");
            entity.Property(e => e.MerchantId).HasColumnName("merchantId");
            entity.Property(e => e.ModifiedAt)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("modifiedAt");
            entity.Property(e => e.NextPaymentDate)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("nextPaymentDate");
            entity.Property(e => e.Payer)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("payer");
            entity.Property(e => e.PayerType)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("payerType");
            entity.Property(e => e.PaymentType)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("paymentType");
            entity.Property(e => e.Reason)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("reason");
            entity.Property(e => e.RequesterId).HasColumnName("requesterId");
            entity.Property(e => e.Rrule)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("rrule");
            entity.Property(e => e.ServiceId).HasColumnName("serviceId");
            entity.Property(e => e.StartDate)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("startDate");
            entity.Property(e => e.Status)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("status");
            entity.Property(e => e.SubscriptionReference)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("subscriptionReference");
            entity.Property(e => e.SubscriptionRequestId)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("subscriptionRequestId");
            entity.Property(e => e.SubscriptionType)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("subscriptionType");
            entity.Property(e => e.TimeStamp)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("timeStamp");
        });

        modelBuilder.Entity<TblTempsubreqstatus>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tbl_tempsubreqstatus");

            entity.Property(e => e.Status)
                .HasDefaultValueSql("0")
                .HasColumnName("status");
            entity.Property(e => e.SubscriptionRequestId)
                .HasMaxLength(255)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("subscriptionRequestId");
        });

        modelBuilder.Entity<Topup>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("topup");

            entity.Property(e => e.Msisdn).HasColumnName("msisdn");
            entity.Property(e => e.SubscriptionRequestId).HasColumnName("subscriptionRequestId");
        });

        modelBuilder.Entity<WebhookWebhook>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("webhook_webhook_pkey");

            entity.ToTable("webhook_webhook");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.CancelledBy)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("cancelledBy");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.DueDate).HasColumnName("dueDate");
            entity.Property(e => e.ErrorCode)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("errorCode");
            entity.Property(e => e.FirstPayment).HasColumnName("firstPayment");
            entity.Property(e => e.Frequency)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("frequency");
            entity.Property(e => e.IsVerify).HasColumnName("is_verify");
            entity.Property(e => e.MerchantShortCode)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("merchantShortCode");
            entity.Property(e => e.Message).HasColumnName("message");
            entity.Property(e => e.NextPaymentDate).HasColumnName("nextPaymentDate");
            entity.Property(e => e.Payer)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("payer");
            entity.Property(e => e.PaymentId).HasColumnName("paymentId");
            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(100)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("paymentStatus");
            entity.Property(e => e.RefundedAmount).HasColumnName("refundedAmount");
            entity.Property(e => e.ReversTrxDate)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("reversTrxDate");
            entity.Property(e => e.ReverseTrxId)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("reverseTrxId");
            entity.Property(e => e.SubscriptionId).HasColumnName("subscriptionId");
            entity.Property(e => e.SubscriptionReference)
                .HasMaxLength(20)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("subscriptionReference");
            entity.Property(e => e.SubscriptionRequestId)
                .HasMaxLength(550)
                .HasColumnName("subscriptionRequestId");
            entity.Property(e => e.SubscriptionStatus)
                .HasMaxLength(100)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("subscriptionStatus");
            entity.Property(e => e.TimeStamp)
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("timeStamp");
            entity.Property(e => e.TrxDate)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("trxDate");
            entity.Property(e => e.TrxId)
                .HasMaxLength(50)
                .HasDefaultValueSql("NULL::character varying")
                .HasColumnName("trxId");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<WebhookWebhookhourlysummery>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("webhook_webhookhourlysummery_pkey");

            entity.ToTable("webhook_webhookhourlysummery");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.HourSlot)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("hour_slot");
            entity.Property(e => e.SameDayChurn).HasColumnName("same_day_churn");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NULL::timestamp without time zone")
                .HasColumnType("timestamp(6) without time zone")
                .HasColumnName("updated_at");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
