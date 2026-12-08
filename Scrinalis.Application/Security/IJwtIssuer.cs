using Scrinalis.Domain.Security;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Scrinalis.Application.Security
{
    public interface IJwtIssuer
    {
        string GetAccessToken(UserClaims userClaims);

        string GetRefreshToken(Guid jwtId);
    }
}
