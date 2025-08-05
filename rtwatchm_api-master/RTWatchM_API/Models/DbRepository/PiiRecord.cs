using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class PiiRecord
{
    /// <summary>
    /// 流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// MemberId(MD5 hash)
    /// </summary>
    public string MemberId { get; set; } = null!;

    /// <summary>
    /// PII 授權內容
    /// </summary>
    public string Content { get; set; } = null!;

    /// <summary>
    /// 是否上傳後端平台
    /// </summary>
    public bool? IsUpload { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 修改時間
    /// </summary>
    public long UpdateTimestamp { get; set; }
}
