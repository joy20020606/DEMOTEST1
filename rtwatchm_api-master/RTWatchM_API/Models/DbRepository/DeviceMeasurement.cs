using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class DeviceMeasurement
{
    /// <summary>
    /// MD5(DeviceID + MeasureTIme)
    /// </summary>
    public string Id { get; set; } = null!;

    /// <summary>
    /// 設備代碼(Mac Address)
    /// </summary>
    public string DeviceId { get; set; } = null!;

    /// <summary>
    /// 量測時間
    /// </summary>
    public long MeasureTime { get; set; }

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
