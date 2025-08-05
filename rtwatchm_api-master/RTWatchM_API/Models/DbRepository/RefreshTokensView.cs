using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class RefreshTokensView
{
    /// <summary>
    /// 流水號
    /// </summary>
    public uint Id { get; set; }

    public int RoleId { get; set; }

    /// <summary>
    /// AccountId
    /// </summary>
    public string AccountId { get; set; } = null!;

    /// <summary>
    /// UUID or php uniqid
    /// </summary>
    public string Token { get; set; } = null!;

    /// <summary>
    /// token開始時間
    /// </summary>
    public long StartTimestamp { get; set; }

    /// <summary>
    /// token截止時間
    /// </summary>
    public long ExpirationTimestamp { get; set; }

    public int? IsEnabled { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 修改時間
    /// </summary>
    public long UpdateTimestamp { get; set; }
}
