using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;

namespace Scrinalis.Domain.Security
{
    [DataContract]
    public sealed class AccessTokenModel
    {
        [DataMember]
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

        [DataMember]
        [JsonPropertyName("refresh_token")]
        public string RefreshToken { get; set; }

    }
}
