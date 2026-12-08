using Microsoft.Extensions.Configuration;
using Scrinalis.Application.Security;
using Scrinalis.Domain.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Claims;
using System.Text;

namespace Scrinalis.Infrastructure.Security
{
    public sealed class JwtIssuer : IJwtIssuer
    {
        private readonly IConfiguration _configuration;

        public JwtIssuer(IConfiguration configuration) => _configuration = configuration;

        public AccessTokenModel Issue(UserClaims claims)
        {
            var tokenExpirationMinutes = int.Parse(_configuration["JwtSettings:ExpireMinutes"]!);
            var refreshTokenExpirationHours = int.Parse(_configuration["JwtSettings:RefreshExpireHour"]!);
            var secretKey = _configuration["JwtSettings:SecretKey"]!;

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };
        }
    }
}
