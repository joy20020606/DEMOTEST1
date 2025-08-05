using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

/// <summary>
/// LINE 使用者資訊
/// </summary>
public partial class LineUser
{
    /// <summary>
    /// LINE ID
    /// </summary>
    public string UserId { get; set; } = null!;

    /// <summary>
    /// 暱稱
    /// </summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// 大頭貼
    /// </summary>
    public string? PictureUrl { get; set; }

    /// <summary>
    /// 加入時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 修改時間
    /// </summary>
    public long UpdateTimestamp { get; set; }
}
