using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models;

/// <summary>
/// 量測數值上下限類別
/// </summary>
public class VitalSignLimitType : ModelBase
{
    /// <summary>
    /// 流水號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 量測鍵值
    /// </summary>
    public string Key { get; set; }

    /// <summary>
    /// 最小值
    /// </summary>
    public float Min { get; set; }

    /// <summary>
    /// 最大值
    /// </summary>
    public float Max { get; set; }
}
