using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class ClinicalNote
{
    /// <summary>
    /// MD5(CardId,GroupNo,RecordTime)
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
    public long RecordTimestamp { get; set; }

    /// <summary>
    /// 0=不分類, 1=照護記錄, 2=護理紀錄, 3=臨床紀錄
    /// </summary>
    public int NoteType { get; set; }

    /// <summary>
    /// 記錄內容
    /// </summary>
    public string Note { get; set; } = null!;

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 更新時間
    /// </summary>
    public long UpdateTimestamp { get; set; }
}
