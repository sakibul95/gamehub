using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class Oauth2ProviderAccesstoken
{
    public long Id { get; set; }

    public string Token { get; set; } = null!;

    public DateTime Expires { get; set; }

    public string Scope { get; set; } = null!;

    public long? ApplicationId { get; set; }

    public int? UserId { get; set; }

    public DateTime Created { get; set; }

    public DateTime Updated { get; set; }

    public long? SourceRefreshTokenId { get; set; }

    public long? IdTokenId { get; set; }

    public string TokenChecksum { get; set; } = null!;

    public virtual Oauth2ProviderApplication? Application { get; set; }

    public virtual Oauth2ProviderIdtoken? IdToken { get; set; }

    public virtual Oauth2ProviderRefreshtoken? Oauth2ProviderRefreshtoken { get; set; }

    public virtual AuthUser? User { get; set; }
}
