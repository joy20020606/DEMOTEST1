using Hanson.Common.Utils;
using Newtonsoft.Json;

namespace RTWatchM_API.Contracts;

/// <summary>
///  Setting
/// </summary>
public partial class SettingContract : ContractBase
{
    /// <summary>
    /// 群組代碼
    /// </summary>
    [JsonProperty("groupNo")]
    public string GroupNo { get; set; }

    /// <summary>
    /// 單位 second
    /// 返回首頁的 Timeout ms
    /// </summary>
    [JsonProperty("pageTimeout")]
    public int PageTimeout { get; set; }

    /// <summary>
    /// 授權說明
    /// </summary>
    [JsonProperty("licenseDescription")]
    public string LicenseDescription { get; set; }
}