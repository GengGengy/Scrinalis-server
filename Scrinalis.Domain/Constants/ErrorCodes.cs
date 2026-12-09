using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Scrinalis.Domain.Constants
{
    /// <summary>
    /// 业务错误描述符
    /// </summary>
    public sealed record ErrorDescriptor(string Code, HttpStatusCode HttpStatus);

    /// <summary>
    /// 统一业务错误码字典
    /// 前端可通过此 code 进行精准的业务提示和逻辑处理
    /// </summary>
    public static class ErrorCodes
    {
        // ==========================================
        // 认证与账号 (Auth & Account)
        // ==========================================
        /// <summary>登录凭据错误</summary>
        public static readonly ErrorDescriptor AuthInvalidCredentials = new ErrorDescriptor("AUTH_INVALID_CREDENTIALS", HttpStatusCode.Unauthorized);
        /// <summary>Access Token 已过期</summary>
        public static readonly ErrorDescriptor AuthTokenExpired = new ErrorDescriptor("AUTH_TOKEN_EXPIRED", HttpStatusCode.Unauthorized);
        /// <summary>Access Token 无效</summary>
        public static readonly ErrorDescriptor AuthTokenInvalid = new ErrorDescriptor("AUTH_TOKEN_INVALID", HttpStatusCode.Unauthorized);
        /// <summary>登录/注册/找回限流</summary>
        public static readonly ErrorDescriptor AuthRateLimited = new ErrorDescriptor("AUTH_RATE_LIMITED", HttpStatusCode.TooManyRequests);
        /// <summary>账号被禁用</summary>
        public static readonly ErrorDescriptor AccountDisabled = new ErrorDescriptor("ACCOUNT_DISABLED", HttpStatusCode.Forbidden);
        /// <summary>未验证邮箱尝试登录</summary>
        public static readonly ErrorDescriptor EmailNotVerified = new ErrorDescriptor("EMAIL_NOT_VERIFIED", HttpStatusCode.Forbidden);
        /// <summary>注册邮箱已存在</summary>
        public static readonly ErrorDescriptor EmailTaken = new ErrorDescriptor("EMAIL_TAKEN", HttpStatusCode.Conflict);
        /// <summary>密码强度不足</summary>
        public static readonly ErrorDescriptor PasswordWeak = new ErrorDescriptor("PASSWORD_WEAK", HttpStatusCode.BadRequest);
        /// <summary>找回/验证 token 无效或过期</summary>
        public static readonly ErrorDescriptor ResetTokenInvalid = new ErrorDescriptor("RESET_TOKEN_INVALID", HttpStatusCode.BadRequest);

        // ==========================================
        // 组织与成员 (Organization & Membership)
        // ==========================================
        /// <summary>orgKey 非法</summary>
        public static readonly ErrorDescriptor OrgKeyInvalid = new ErrorDescriptor("ORG_KEY_INVALID", HttpStatusCode.BadRequest);
        /// <summary>orgKey 占用（含已归档）</summary>
        public static readonly ErrorDescriptor OrgKeyTaken = new ErrorDescriptor("ORG_KEY_TAKEN", HttpStatusCode.Conflict);
        /// <summary>组织名缺失</summary>
        public static readonly ErrorDescriptor OrgNameRequired = new ErrorDescriptor("ORG_NAME_REQUIRED", HttpStatusCode.BadRequest);
        /// <summary>组织 Suspended/ReadOnly 写拒绝</summary>
        public static readonly ErrorDescriptor OrgUnavailable = new ErrorDescriptor("ORG_UNAVAILABLE", HttpStatusCode.Forbidden);
        /// <summary>组织上下文过期（org_ver 不匹配）</summary>
        public static readonly ErrorDescriptor OrgContextStale = new ErrorDescriptor("ORG_CONTEXT_STALE", HttpStatusCode.Unauthorized);
        /// <summary>重复加入组织</summary>
        public static readonly ErrorDescriptor MembershipExists = new ErrorDescriptor("MEMBERSHIP_EXISTS", HttpStatusCode.Conflict);
        /// <summary>移除最后一条成员关系（v2.3）</summary>
        public static readonly ErrorDescriptor LastOrgMembership = new ErrorDescriptor("LAST_ORG_MEMBERSHIP", HttpStatusCode.Conflict);

        // ==========================================
        // 空间与页面 (Space & Page)
        // ==========================================
        /// <summary>spaceKey 非法</summary>
        public static readonly ErrorDescriptor SpaceKeyInvalid = new ErrorDescriptor("SPACE_KEY_INVALID", HttpStatusCode.BadRequest);
        /// <summary>spaceKey 占用</summary>
        public static readonly ErrorDescriptor SpaceKeyTaken = new ErrorDescriptor("SPACE_KEY_TAKEN", HttpStatusCode.Conflict);
        /// <summary>删除默认空间（v2.3）</summary>
        public static readonly ErrorDescriptor DefaultSpaceProtected = new ErrorDescriptor("DEFAULT_SPACE_PROTECTED", HttpStatusCode.Conflict);
        /// <summary>标题超长（200 字）</summary>
        public static readonly ErrorDescriptor TitleTooLong = new ErrorDescriptor("TITLE_TOO_LONG", HttpStatusCode.BadRequest);
        /// <summary>无 Edit 权或页面锁定</summary>
        public static readonly ErrorDescriptor PageNotEditable = new ErrorDescriptor("PAGE_NOT_EDITABLE", HttpStatusCode.Forbidden);
        /// <summary>保存冲突（details.blockDiff）</summary>
        public static readonly ErrorDescriptor PageVersionConflict = new ErrorDescriptor("PAGE_VERSION_CONFLICT", HttpStatusCode.Conflict);

        // ==========================================
        // 其他通用资源 (Common & Resources)
        // ==========================================
        /// <summary>分页游标非法</summary>
        public static readonly ErrorDescriptor CursorInvalid = new ErrorDescriptor("CURSOR_INVALID", HttpStatusCode.BadRequest);
        /// <summary>单文件 > 100MB</summary>
        public static readonly ErrorDescriptor UploadTooLarge = new ErrorDescriptor("UPLOAD_TOO_LARGE", HttpStatusCode.RequestEntityTooLarge);
        /// <summary>非评论作者且非系统管理员尝试删除评论</summary>
        public static readonly ErrorDescriptor CommentDeleteForbidden = new ErrorDescriptor("COMMENT_DELETE_FORBIDDEN", HttpStatusCode.Forbidden);
        /// <summary>类型/魔数拒绝</summary>
        public static readonly ErrorDescriptor UploadTypeRejected = new ErrorDescriptor("UPLOAD_TYPE_REJECTED", HttpStatusCode.UnsupportedMediaType);
        /// <summary>邀请过期</summary>
        public static readonly ErrorDescriptor InvitationExpired = new ErrorDescriptor("INVITATION_EXPIRED", HttpStatusCode.BadRequest);
        /// <summary>导出任务失败</summary>
        public static readonly ErrorDescriptor ExportTaskFailed = new ErrorDescriptor("EXPORT_TASK_FAILED", HttpStatusCode.InternalServerError);
        /// <summary>发送邮件发生异常</summary>
        public static readonly ErrorDescriptor SendMailFailed = new ErrorDescriptor("SEND_MAIL_FAILED", HttpStatusCode.InternalServerError);

        // ==========================================
        // 管理员权限 (System Admin)
        // ==========================================
        /// <summary>移除最后一名系统管理员</summary>
        public static readonly ErrorDescriptor LastSysadminRemoval = new ErrorDescriptor("LAST_SYSADMIN_REMOVAL", HttpStatusCode.Forbidden);
        /// <summary>需要系统管理员权限</summary>
        public static readonly ErrorDescriptor SysadminRequired = new ErrorDescriptor("SYSADMIN_REQUIRED", HttpStatusCode.Forbidden);
        /// <summary>系统管理员自我撤销</summary>
        public static readonly ErrorDescriptor SysadminSelfRevoke = new ErrorDescriptor("SYSADMIN_SELF_REVOKE", HttpStatusCode.Conflict);
    }
}
