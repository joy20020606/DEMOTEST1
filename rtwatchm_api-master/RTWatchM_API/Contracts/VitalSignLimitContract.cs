using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Enums;
using RTWatchM_API.Utils;

namespace RTWatchM_API.Contracts;

public partial class VitalSignLimitContract : VitalSignLimitBaseContract
{
    /// <summary>
    /// ID
    /// </summary>
    [JsonProperty("id")]
    public string Id { get; set; }
    /// <summary>
    /// 病歷號
    /// </summary>
    [JsonProperty("cardId")]
    public string CardId { get; set; }
}
public partial class VitalSignLimitBaseContract
{
    /// <summary>
    /// 量測鍵值
    /// </summary>
    [JsonProperty("key")]
    public string Key { get; set; }

    /// <summary>
    /// 最小值
    /// </summary>
    [JsonProperty("min")]
    public float Min { get; set; }

    /// <summary>
    /// 最大值
    /// </summary>
    [JsonProperty("max")]
    public float Max { get; set; }
}