using Scrinalis.Application.Security;
using Scrinalis.Domain.Constants;
using Scrinalis.Domain.Exceptions;
using Scrinalis.Domain.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Scrinalis.Infrastructure.Security
{
    public class Authenticator : IAuthenticator
    {
        private readonly IJwtIssuer _jwtIssuer;
        
        public Authenticator(IJwtIssuer jwtIssuer)
        {
            _jwtIssuer = jwtIssuer;
        }

        public TokenModel Issue(IssueModel loginModel)
        {
            //TODO 查库
            var jwtId = Guid.NewGuid();
            var userId = (Guid)default;
            var email = string.Empty;
            var admin = false;
            var organizationClaims = new List<OrganizationClaim>
            {
                new OrganizationClaim
                {
                    IsCurrent = true,
                    OrganizationId = Guid.NewGuid()
                }
            };

            var userClaims = new UserClaims
            {
                JWTId = jwtId,
                UserId = userId,
                Email = email,
                SystemAdmin = admin,
                Timestamp = DateTimeOffset.UtcNow,
                Organizations = organizationClaims
            };
            return new TokenModel
            {
                AccessToken = _jwtIssuer.GetAccessToken(userClaims),
                RefreshToken = _jwtIssuer.GetRefreshToken(jwtId)
            };
        }
    }
}
