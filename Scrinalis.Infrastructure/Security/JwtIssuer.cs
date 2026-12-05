using Scrinalis.Application.Security;
using Scrinalis.Domain.Security;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Scrinalis.Infrastructure.Security
{
    public class JwtIssuer : IJwtIssuer
    {
        public string Issue(UserClaims claims)
        {
            throw new NotImplementedException();
        }

        public ClaimsPrincipal Validate(string token)
        {
            throw new NotImplementedException();
        }
    }
}
