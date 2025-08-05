using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Enums;

namespace RTWatchM_API.Contracts;

/// <summary>
///  DeviceStatusContract
/// </summary>
public partial class DeviceStatusContract
{
    /// <summary>
    /// 設備名稱
    /// </summary>
    [JsonProperty("name")]
    public string DeviceName { get; set; }

    /// <summary>
    /// MAC 位址
    /// </summary>
    [JsonProperty("mac")]
    public string DeviceId { get; set; }

    /// <summary>
    /// 測量時間
    /// </summary>
    [JsonProperty("measurementTime")]
    public long MeasurementTime { get; set; }

    /// <summary>
    /// 是否運作中
    /// </summary>
    [JsonProperty("isAlive")]
    public bool IsAlive { get; set; }
}