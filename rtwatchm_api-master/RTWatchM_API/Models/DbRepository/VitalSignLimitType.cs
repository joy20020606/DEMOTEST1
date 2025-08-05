using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

/// <summary>
/// 量測數值上下限類別
/// </summary>
public partial class VitalSignLimitType
{
    /// <summary>
    /// 流水號
    /// </summary>
    public int Id { get; set; }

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
    /// 修改時間
    /// </summary>
    public long UpdateTimestamp { get; set; }

    public virtual Measure KeyNavigation { get; set; } = null!;
}
