using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Enums;
using RTWatchM_API.Utils;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace RTWatchM_API.Contracts;

public partial class VitalSignLimitCreationContract
{
    /// <summary>
    /// ID
    /// </summary>
    [JsonIgnore]
    public string Id => CommonUtils.GetHashId(CardId, Key);
    /// <summary>
    /// 病歷號
    /// </summary>
    [JsonProperty("cardId")]
    public string CardId { get; set; }

    /// <summary>
    /// 量測鍵值
    /// </summary>
    [JsonProperty("key")]
    public string Key { get; set; }

    /// <summary>
    /// 最小值
    /// </summary>
    [Range(0, float.MaxValue, ErrorMessage = "最小值必須大於或等於 0")]
    [JsonProperty("min")]
    public float Min { get; set; }

    /// <summary>
    /// 最大值
    /// </summary>
    [Range(0, float.MaxValue, ErrorMessage = "最大值必須大於或等於 0")]
    [JsonProperty("max")]
    public float Max { get; set; }
}