using Scrinalis.Domain.Constants;
using Scrinalis.Domain.Security;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace Scrinalis.Domain.Expand
{
    public static class UserClaimsExpand
    {
        public static List<Claim> ToClaimList(this UserClaims userClaims)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypeName.JWT_ID, userClaims.JWTId.ToString()),
                new Claim(ClaimTypeName.USER_ID, userClaims.UserId.ToString()),
                new Claim(ClaimTypeName.EMAIL, userClaims.Email),
                new Claim(ClaimTypeName.SYS_ADMIN, userClaims.SystemAdmin.ToString()),
                new Claim(ClaimTypeName.TIMESTAMP, userClaims.Timestamp.ToString())
            };

            if (userClaims.Organizations != null)
            {
                var orgJson = JsonSerializer.Serialize(userClaims.Organizations);
                claims.Add(new Claim(ClaimTypeName.ORG_INFO, orgJson));
            }

            return claims;
        }

        public static UserClaims FromClaims(this ClaimsPrincipal principal)
        {
            var claims = principal.Claims;

            // MapInboundClaims=false 时读原始名；否则 email 会被映射成长 URI
            Guid.TryParse(claims.FirstOrDefault(f => ClaimTypeName.JWT_ID.Equals(f.Type)).Value, out var jwtId);
            Guid.TryParse(claims.FirstOrDefault(f => ClaimTypeName.USER_ID.Equals(f.Type)).Value, out var userId);

            var email = claims.FirstOrDefault(f => ClaimTypeName.EMAIL.Equals(f.Type)).Value;
            bool.TryParse(claims.FirstOrDefault(f => ClaimTypeName.SYS_ADMIN.Equals(f.Type)).Value, out var sysAdmin);
            DateTimeOffset.TryParse(claims.FirstOrDefault(f => ClaimTypeName.TIMESTAMP.Equals(f.Type))?.Value, out var timestamp);

            List<OrganizationClaim> orgs = [];
            var orgJson = claims.FirstOrDefault(f => ClaimTypeName.ORG_INFO.Equals(f.Type))?.Value;
            if (!string.IsNullOrEmpty(orgJson))
                orgs = JsonSerializer.Deserialize<List<OrganizationClaim>>(orgJson) ?? [];

            return new UserClaims
            {
                JWTId = jwtId,
                UserId = userId,
                Email = email,
                SystemAdmin = sysAdmin,
                Timestamp = timestamp,
                Organizations = orgs
            };
        }
    }
}
