using Scrinalis.Domain.Security;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Scrinalis.Application.Security
{
    public interface IJwtIssuer
    {
        AccessTokenModel Issue(UserClaims claims);
    }
}
