using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

/// <summary>
/// 存放檔案使用
/// </summary>
public partial class PatientFileRecord
{
    /// <summary>
    /// 自動加號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 綁定代碼(非唯一值)
    /// </summary>
    public string CardId { get; set; } = null!;

    /// <summary>
    /// MD5(CardId)
    /// </summary>
    public string CardIdHash { get; set; } = null!;

    /// <summary>
    /// 依自行指定檔案分類
    /// </summary>
    public string Type { get; set; } = null!;

    /// <summary>
    /// 檔案產出時間
    /// </summary>
    public long RecordTimestamp { get; set; }

    /// <summary>
    /// 檔案名稱
    /// </summary>
    public string FileName { get; set; } = null!;

    /// <summary>
    /// 副檔名
    /// </summary>
    public string ExtensionName { get; set; } = null!;

    /// <summary>
    /// 檔案取得來源
    /// </summary>
    public string? SourceClient { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 修改時間
    /// </summary>
    public long UpdateTimestamp { get; set; }
}
