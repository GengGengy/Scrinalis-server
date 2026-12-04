using System;
using System.Collections.Generic;
using System.Text;

namespace Scrinalis.Domain.Security
{
    public class UserClaims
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
        
    }
}
