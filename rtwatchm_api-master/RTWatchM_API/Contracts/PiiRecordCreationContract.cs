using Hanson.Common.Utils;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace RTWatchM_API.Contracts;

/// <summary>
///  PiiRecord 建立 contract
/// </summary>
public partial class PiiRecordCreationContract
{

    /// <summary>
    ///  群組代碼
    /// </summary>
    [JsonProperty("groupNo")]
    public string GroupNo { get; set; }

    /// <summary>
    ///  卡片Id 
    /// </summary>
    [JsonProperty("cardId")]
    public string CardId { get; set; }

    /// <summary>
    ///  內容  
    /// </summary>
    [JsonProperty("content")]
    public string Content { get; set; }

    /// <summary>
    ///  是否上傳  
    /// </summary>
    [JsonProperty("isUpload")]
    public bool IsUpload { get; set; }
    /// <summary>
    /// 建檔時間
    /// </summary>
    [JsonIgnore]
    public long CreateTimestamp { get; set; } = DateTime.Now.ToUnixTimestamp();

    /// <summary>
    /// 更新時間
    /// </summary>
    [JsonIgnore]
    public long UpdateTimestamp { get; set; } = DateTime.Now.ToUnixTimestamp();
}