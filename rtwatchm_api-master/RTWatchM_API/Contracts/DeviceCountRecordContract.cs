using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Enums;

namespace RTWatchM_API.Contracts;

/// <summary>
///  DeviceCountRecordContract
/// </summary>
public partial class DeviceCountRecordContract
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
    /// 測量日期
    /// </summary>
    [JsonProperty("measurementDate")]
    public long MeasureDate { get; set; }

    /// <summary>
    /// 測量次數
    /// </summary>
    [JsonProperty("count")]
    public int Count { get; set; }
}