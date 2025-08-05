using Hanson.Common.Utils;
using Newtonsoft.Json;

namespace RTWatchM_API.Models;

/// <summary>
///  Setting
/// </summary>
public partial class Setting
{
    /// <summary>
    /// 群組代碼
    /// </summary>
    public string GroupNo { get; set; }

    /// <summary>
    /// 單位 second
    /// 返回首頁的 Timeout ms
    /// </summary>
    public int PageTimeout { get; set; }

    /// <summary>
    /// 授權說明
    /// </summary>
    public string LicenseDescription { get; set; }

    /// <summary>
    /// 建檔時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 更新時間
    /// </summary>
    public long UpdateTimestamp { get; set; }
}