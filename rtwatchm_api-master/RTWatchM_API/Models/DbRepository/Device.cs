using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class Device
{
    /// <summary>
    /// 設備代碼
    /// </summary>
    public string DeviceId { get; set; } = null!;

    /// <summary>
    /// 設備名稱
    /// </summary>
    public string DeviceName { get; set; } = null!;

    /// <summary>
    /// 類別
    /// </summary>
    public int DeviceType { get; set; }

    /// <summary>
    /// 平台
    /// </summary>
    public string? Platform { get; set; }

    /// <summary>
    /// 是否啟用 TRUE:1,FALSE:0
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 修改時間
    /// </summary>
    public long UpdateTimestamp { get; set; }

    public virtual ICollection<DeviceMeasurement> DeviceMeasurements { get; set; } = new List<DeviceMeasurement>();

    public virtual ICollection<MeasurementSummary> MeasurementSummaries { get; set; } = new List<MeasurementSummary>();
}
