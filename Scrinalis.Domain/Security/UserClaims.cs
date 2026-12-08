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
        /// 生成时间
        /// </summary>
        public DateTimeOffset Timestamp { get; set; }

        /// <summary>
        /// 组织信息
        /// </summary>
        public List<OrganizationClaim> Organizations { get; set; }
    }

    public sealed class OrganizationClaim
    {
        /// <summary>
        /// 当前组织
        /// </summary>
        public bool IsCurrent { get; set; }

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