using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

/// <summary>
/// 存放檔案使用
/// </summary>
public partial class EmsfileRecord
{
    /// <summary>
    /// 自動加號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 綁定代碼(非唯一值)
    /// </summary>
    public string RecordId { get; set; } = null!;

    /// <summary>
    /// 依自行指定檔案分類
    /// </summary>
    public string Type { get; set; } = null!;

    /// <summary>
    /// 檔案名稱
    /// </summary>
    public string FileName { get; set; } = null!;

    /// <summary>
    /// 副檔名
    /// </summary>
    public string ExtensionName { get; set; } = null!;

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 修改時間
    /// </summary>
    public long UpdateTimestamp { get; set; }

    public virtual Emsrecord Record { get; set; } = null!;
}
