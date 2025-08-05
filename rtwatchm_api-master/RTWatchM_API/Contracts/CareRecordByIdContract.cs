using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Enums;

namespace RTWatchM_API.Contracts;

public partial class CareRecordByIdContract
{
    /// <summary>
    /// 維護人員
    /// </summary>
    [JsonProperty("maintainer")]
    public string Maintainer { get; set; }

    /// <summary>
    /// 紀錄時間
    /// </summary>
    [JsonProperty("recordTimestamp")]
    public long RecordTimestamp { get; set; }

    /// <summary>
    /// 維護角色
    /// </summary>
    /// <remarks>0=個管師,1=醫師</remarks>
    [JsonProperty("maintainRole")]
    public MaintainCareRecordRoles MaintainRole { get; set; }

    /// <summary>
    /// 維護方式
    /// </summary>
    [JsonProperty("maintainMethod")]
    public MaintainMethod? MaintainMethod { get; set; }

    /// <summary>
    /// 紀錄內容
    /// </summary>
    [JsonProperty("content")]
    public string Content { get; set; }
}
