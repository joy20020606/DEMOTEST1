using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

/// <summary>
/// 量測數值上下限
/// </summary>
public partial class VitalSignLimitRecord
{
    /// <summary>
    /// MD5(CardId,Key)
    /// </summary>
    public string Id { get; set; } = null!;

    /// <summary>
    /// 病歷號(AES256加密)
    /// </summary>
    public string CardId { get; set; } = null!;

    /// <summary>
    /// 量測鍵值
    /// </summary>
    public string Key { get; set; } = null!;

    /// <summary>
    /// 最小值
    /// </summary>
    public float Min { get; set; }

    /// <summary>
    /// 最大值
    /// </summary>
    public float Max { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 更新時間
    /// </summary>
    public long UpdateTimestamp { get; set; }

    public virtual Measure KeyNavigation { get; set; } = null!;
}
