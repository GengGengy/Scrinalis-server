using System;
using System.Collections.Generic;
using System.Text;

namespace Scrinalis.Domain.Constants
{
    public static class MailMessageTemplate
    {
        private const string REGISTEREMAIL_TITLE = "关于注册Scrinalis的验证码-About the verification code for registering Scrinalis";
        private const string REGISTEREMAIL_CONTENT = @"
【Scrinalis】
您好！
您正在进行账号注册，验证码：{code}，有效期 {expireMinute} 分钟。
验证码仅用于本次身份核验，请勿转发给其他人。若不是您本人发起注册，请不要操作并忽略本条信息。

[Scrinalis]
Hello!
You are registering an account. Your verification code: {code}, valid for {expireMinute} minutes.
This code is only for identity verification. Do not forward it. If you did not initiate this registration, please ignore this message.";

        /// <summary>
        /// 获取注册邮件抬头
        /// </summary>
        /// <returns></returns>
        public static string GetRegisterEmailTitle()
        {
            return REGISTEREMAIL_TITLE;
        }

        /// <summary>
        /// 获取注册邮件模板
        /// </summary>
        /// <param name="code">验证码</param>
        /// <param name="expireMinute">有效分钟数</param>
        /// <returns>填充好的邮件正文</returns>
        public static string GetRegisterEmailContent(string code, int expireMinute = 10)
        {
            return REGISTEREMAIL_CONTENT
                .Replace("{code}", code)
                .Replace("{expireMinute}", expireMinute.ToString());
        }
    }
}
