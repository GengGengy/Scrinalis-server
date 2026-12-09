using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;

namespace Scrinalis.Domain.Security
{
    [DataContract]
    public sealed class RegisterModel : IssueModel
    {
        [DataMember]
        [JsonPropertyName("name")]
        [Required(ErrorMessage = "名称不能为空")]
        [MaxLength(20, ErrorMessage = "名称长度不能超过20个字符")]
        public string Name { get; set; }

        [DataMember]
        [JsonPropertyName("verificationCode")]
        [Required(ErrorMessage = "验证码不能为空")]
        [StringLength(6, ErrorMessage = "验证码应为6位数字")]
        public string VerificationCode { get; set; }

        [DataMember]
        [JsonPropertyName("agreeRule")]
        [Required(ErrorMessage = "注册前必须同意服务条款与隐私政策")]
        public bool? AgreeRule { get; set; }
    }
}
