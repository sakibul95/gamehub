using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class Oauth2ProviderApplication
{
    public long Id { get; set; }

    public string ClientId { get; set; } = null!;

    public string RedirectUris { get; set; } = null!;

    public string ClientType { get; set; } = null!;

    public string AuthorizationGrantType { get; set; } = null!;

    public string ClientSecret { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int? UserId { get; set; }

    public bool SkipAuthorization { get; set; }

    public DateTime Created { get; set; }

    public DateTime Updated { get; set; }

    public string Algorithm { get; set; } = null!;

    public string PostLogoutRedirectUris { get; set; } = null!;

    public bool HashClientSecret { get; set; }

    public string AllowedOrigins { get; set; } = null!;

    public virtual ICollection<Oauth2ProviderAccesstoken> Oauth2ProviderAccesstokens { get; set; } = new List<Oauth2ProviderAccesstoken>();

    public virtual ICollection<Oauth2ProviderIdtoken> Oauth2ProviderIdtokens { get; set; } = new List<Oauth2ProviderIdtoken>();

    public virtual ICollection<Oauth2ProviderRefreshtoken> Oauth2ProviderRefreshtokens { get; set; } = new List<Oauth2ProviderRefreshtoken>();

    public virtual AuthUser? User { get; set; }
}
