using Scrinalis.Application.Security;
using Scrinalis.Domain.Constants;
using Scrinalis.Domain.Exceptions;
using Scrinalis.Domain.Expand;
using Scrinalis.Domain.Helper;
using Scrinalis.Domain.Security;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;

namespace Scrinalis.Infrastructure.Security
{
    public class Authenticator : IAuthenticator
    {
        private readonly IJwtIssuer _jwtIssuer;
        private readonly IDatabase _redis;

        public Authenticator(IJwtIssuer jwtIssuer, IConnectionMultiplexer connectionMultiplexer)
        {
            _jwtIssuer = jwtIssuer;
            _redis = connectionMultiplexer.GetDatabase();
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

        public async Task SendRegisterEmailAsync(string email)
        {
            var expireMinutes = 10;
            var verificationCode = 6.RandomNumString();
            if(!_redis.StringSet($"verify:email:{email}", verificationCode, TimeSpan.FromMinutes(expireMinutes)))
                throw new ScrinalisException(ErrorCodes.SendMailFailed, "存储验证码发生错误");
            var emailTitle = MailMessageTemplate.GetRegisterEmailTitle();
            var emailContent = MailMessageTemplate.GetRegisterEmailContent(verificationCode, expireMinutes);
            await MailHelper.SendByYeahAsync(email, emailTitle, emailContent);
        }
    }
}
