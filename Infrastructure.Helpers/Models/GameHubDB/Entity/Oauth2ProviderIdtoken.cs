using System;
using System.Collections.Generic;

namespace Infrastructure.Helpers.Models.GameHubDB.Entity;

public partial class Oauth2ProviderIdtoken
{
    public long Id { get; set; }

    public string Jti { get; set; } = null!;

    public DateTime Expires { get; set; }

    public string Scope { get; set; } = null!;

    public DateTime Created { get; set; }

    public DateTime Updated { get; set; }

    public long? ApplicationId { get; set; }

    public int? UserId { get; set; }

    public virtual Oauth2ProviderApplication? Application { get; set; }

    public virtual Oauth2ProviderAccesstoken? Oauth2ProviderAccesstoken { get; set; }

    public virtual AuthUser? User { get; set; }
}
