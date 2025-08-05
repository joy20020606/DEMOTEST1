using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class SportRecord
{
    /// <summary>
    /// MD5(CardId,GroupNo,MeasureTime)
    /// </summary>
    public string Id { get; set; } = null!;

    /// <summary>
    /// 卡片代碼(AES256加密)
    /// </summary>
    public string CardId { get; set; } = null!;

    /// <summary>
    /// 群組代碼
    /// </summary>
    public string GroupNo { get; set; } = null!;

    /// <summary>
    /// MD5(CardId&amp;GroupNo)
    /// </summary>
    public string MemberId { get; set; } = null!;

    /// <summary>
    /// 紀錄時間
    /// </summary>
    public long SportTimestamp { get; set; }

    /// <summary>
    /// 0=不分類
    /// </summary>
    public int SportCategory { get; set; }

    /// <summary>
    /// 0=不分類
    /// </summary>
    public int SportType { get; set; }

    /// <summary>
    /// 使用或上傳設備
    /// </summary>
    public string SportDevice { get; set; } = null!;

    /// <summary>
    /// 存放在FileRecord中的檔案 ID
    /// </summary>
    public string? FileId { get; set; }

    /// <summary>
    /// 資料來源
    /// </summary>
    public string? SourceClient { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 更新時間
    /// </summary>
    public long UpdateTimestamp { get; set; }
}
