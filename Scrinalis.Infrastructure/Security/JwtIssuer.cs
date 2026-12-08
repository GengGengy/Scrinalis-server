using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Scrinalis.Application.Security;
using Scrinalis.Domain.Constants;
using Scrinalis.Domain.Exceptions;
using Scrinalis.Domain.Expand;
using Scrinalis.Domain.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Scrinalis.Infrastructure.Security
{
    public sealed class JwtIssuer : IJwtIssuer
    {
        private readonly IConfiguration _configuration;
        private static readonly JsonWebTokenHandler Handler = new JsonWebTokenHandler();

        public JwtIssuer(IConfiguration configuration) => _configuration = configuration;

        public string GetAccessToken(UserClaims userClaims)
        {
            var issuer = _configuration["JwtSettings:Issuer"]!;
            var audience = _configuration["JwtSettings:Audience"]!;
            var tokenExpirationMinutes = int.Parse(_configuration["JwtSettings:ExpireMinutes"]!);
            var refreshTokenExpirationHours = int.Parse(_configuration["JwtSettings:RefreshExpireHour"]!);
            var secretKey = _configuration["JwtSettings:SecretKey"]!;
            var creds = new SigningCredentials(new SymmetricSecurityKey(Convert.FromBase64String(secretKey)), SecurityAlgorithms.HmacSha256);
            var claims = userClaims.ToClaimList();
            var accessToken = Handler.CreateToken(new SecurityTokenDescriptor
            {
                Issuer = issuer,
                Audience = audience,
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(tokenExpirationMinutes),
                SigningCredentials = creds
            });
            return accessToken;
        }

        public string GetRefreshToken(Guid jwtId)
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }
    }
}
