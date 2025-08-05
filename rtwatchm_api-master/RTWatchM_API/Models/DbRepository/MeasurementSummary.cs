using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class MeasurementSummary
{
    /// <summary>
    /// MD5(DeviceID + MeasureDate)
    /// </summary>
    public string Id { get; set; } = null!;

    /// <summary>
    /// 設備代碼
    /// </summary>
    public string DeviceId { get; set; } = null!;

    /// <summary>
    /// 量測日期
    /// </summary>
    public long MeasureDate { get; set; }

    /// <summary>
    /// 量測時間
    /// </summary>
    public long MeasureTime { get; set; }

    /// <summary>
    /// 量測次數
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 修改時間
    /// </summary>
    public long UpdateTimestamp { get; set; }

    public virtual Device Device { get; set; } = null!;
}
