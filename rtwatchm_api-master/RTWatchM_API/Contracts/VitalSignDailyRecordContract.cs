using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Enums;

namespace RTWatchM_API.Contracts;

public partial class VitalSignDailyRecordContract : ContractBase
{

    /// <summary>
    /// 量測時間
    /// </summary>
    [JsonProperty("measureTimestamp")]
    public long MeasureTimestamp { get; set; }

    /// <summary>
    /// 量測生理資料
    /// </summary>
    [JsonProperty("vitalSignDetails")]
    public Dictionary<string, object?> Values { get; set; }

    /// <summary>
    /// 照護記錄
    /// </summary>
    [JsonProperty("remark")]
    public string Remark { get; set; }
}