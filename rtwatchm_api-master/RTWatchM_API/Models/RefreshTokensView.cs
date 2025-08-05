using RTWatchM_API.Enums;
using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models;

public class RefreshTokensView:ModelBase
{
    /// <summary>
    /// 流水號
    /// </summary>
    public uint Id { get; set; }

    /// <summary>
    /// AccountId
    /// </summary>
    public string AccountId { get; set; }

    /// <summary>
    /// AccountId
    /// </summary>
    public Roles Role { get; set; }

    /// <summary>
    /// UUID or php uniqid
    /// </summary>
    public string Token { get; set; }

    /// <summary>
    /// token開始時間
    /// </summary>
    public long StartTimestamp { get; set; }

    /// <summary>
    /// token截止時間
    /// </summary>
    public long ExpirationTimestamp { get; set; }

    /// <summary>
    /// RefreshToken 是否有效
    /// </summary>
    public bool IsEnabled { get; set; }
}
