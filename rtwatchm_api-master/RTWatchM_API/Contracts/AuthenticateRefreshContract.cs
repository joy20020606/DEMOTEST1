using Newtonsoft.Json;
using System;
using System.Collections.Generic;
#nullable disable

namespace RTWatchM_API.Contracts;

/// <summary>
///  驗證使用者資訊
/// </summary>
public partial class AuthenticateRefreshContract
{
    /// <summary>
    /// RefreshToken
    /// </summary>
    [JsonProperty("refreshToken")]
    public string RefreshToken { get; set; } 
}