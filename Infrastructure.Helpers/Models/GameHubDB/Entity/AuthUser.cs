using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class AuthUser
{
    public int Id { get; set; }

    public string Password { get; set; } = null!;

    public DateTime? LastLogin { get; set; }

    public bool IsSuperuser { get; set; }

    public string Username { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public bool IsStaff { get; set; }

    public bool IsActive { get; set; }

    public DateTime DateJoined { get; set; }

    public virtual ICollection<AccountsMediaplacementtype> AccountsMediaplacementtypeCreatedBies { get; set; } = new List<AccountsMediaplacementtype>();

    public virtual ICollection<AccountsMediaplacementtype> AccountsMediaplacementtypeUpdatedBies { get; set; } = new List<AccountsMediaplacementtype>();

    public virtual AccountsUserprofile? AccountsUserprofile { get; set; }

    public virtual ICollection<AuthUserGroup> AuthUserGroups { get; set; } = new List<AuthUserGroup>();

    public virtual ICollection<AuthUserUserPermission> AuthUserUserPermissions { get; set; } = new List<AuthUserUserPermission>();

    public virtual AuthtokenToken? AuthtokenToken { get; set; }

    public virtual ICollection<DjangoAdminLog> DjangoAdminLogs { get; set; } = new List<DjangoAdminLog>();

    public virtual ICollection<GamesCategory> GamesCategoryCreatedBies { get; set; } = new List<GamesCategory>();

    public virtual ICollection<GamesCategory> GamesCategoryUpdatedBies { get; set; } = new List<GamesCategory>();

    public virtual ICollection<GamesGame> GamesGameCreatedBies { get; set; } = new List<GamesGame>();

    public virtual ICollection<GamesGame> GamesGameUpdatedBies { get; set; } = new List<GamesGame>();

    public virtual ICollection<Oauth2ProviderAccesstoken> Oauth2ProviderAccesstokens { get; set; } = new List<Oauth2ProviderAccesstoken>();

    public virtual ICollection<Oauth2ProviderApplication> Oauth2ProviderApplications { get; set; } = new List<Oauth2ProviderApplication>();

    public virtual ICollection<Oauth2ProviderIdtoken> Oauth2ProviderIdtokens { get; set; } = new List<Oauth2ProviderIdtoken>();

    public virtual ICollection<Oauth2ProviderRefreshtoken> Oauth2ProviderRefreshtokens { get; set; } = new List<Oauth2ProviderRefreshtoken>();

    public virtual ICollection<ReportWinner> ReportWinners { get; set; } = new List<ReportWinner>();

    public virtual ICollection<SubscriptionSubscription> SubscriptionSubscriptions { get; set; } = new List<SubscriptionSubscription>();
}
