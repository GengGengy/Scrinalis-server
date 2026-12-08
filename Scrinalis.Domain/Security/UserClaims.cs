using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace Scrinalis.Domain.Security
{
    public sealed class UserClaims
    {
        /// <summary>
        /// JWT唯一ID
        /// </summary>
        public Guid JWTId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 用户邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 是否为系统管理员
        /// </summary>
        public bool SystemAdmin { get; set; }

        /// <summary>
        /// 生成时间戳
        /// </summary>
        public string Timestamp { get; set; }

        /// <summary>
        /// 组织信息
        /// </summary>
        public List<OrganizationClaims> Organizations { get; set; }



        public static List<Claim> ToClaims(this UserClaims userClaims)
        {
            var claims = new List<Claim>
            {
                new Claim("jwt_id", userClaims.JWTId.ToString()),
                new Claim("sub", userClaims.UserId.ToString()),
                new Claim("email", userClaims.Email),
                new Claim("sys_admin", userClaims.SystemAdmin.ToString()),
                new Claim("ts", userClaims.Timestamp)
            };

            if (userClaims.Organizations != null)
            {
                var orgJson = JsonSerializer.Serialize(userClaims.Organizations);
                claims.Add(new Claim("orgs", orgJson));
            }

            return claims;
        }

    }

    public sealed class OrganizationClaims
    {
        /// <summary>
        /// 组织ID
        /// </summary>
        public Guid OrganizationId { get; set; }

        /// <summary>
        /// 组织角色
        /// </summary>
        public string Role { get; set; }

    }
}