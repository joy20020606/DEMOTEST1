using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Enums;

namespace RTWatchM_API.Contracts;

public partial class VitalSignRecordUpdateContract
{
    /// <summary>
    /// 上傳狀態
    /// </summary>
    [JsonProperty("uploadState")]
    public UploadStatus UploadState { get; set; } = UploadStatus.Success;


    /// <summary>
    /// 更新時間
    /// </summary>
    [JsonProperty("updateTimestamp")]
    public long UpdateTimestamp { get; set; } = DateTime.Now.ToUnixTimestamp();

}