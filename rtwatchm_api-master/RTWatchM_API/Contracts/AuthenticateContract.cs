using Hanson.Common.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
#nullable disable

namespace RTWatchM_API.Contracts;

/// <summary>
///  驗證使用者資訊
/// </summary>
public partial class AuthenticateContract
{
    /// <summary>
    /// AccountId
    /// </summary>
    [JsonIgnore]
    public string AccountId
    {
        get
        {
            return Account.ToLower().ToMD5();
        }
    }
    /// <summary>
    /// User Name
    /// </summary>
    [JsonProperty("account")]
    public string Account { get; set; }

    /// <summary>
    /// Password
    /// </summary>
    [JsonProperty("password")]
    public string Password { get; set; }

    
}