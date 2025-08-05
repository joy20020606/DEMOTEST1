using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Enums;

namespace RTWatchM_API.Contracts;

public partial class MedicalFileRecordByIdContract
{
    /// <summary>
    /// 測量項目
    /// </summary>
    [JsonProperty("type")]
    public string Type { get; set; }

    /// <summary>
    /// 量測時間
    /// </summary>
    [JsonProperty("measureTimestamp")]
    public long MeasureTimestamp { get; set; }

    /// <summary>
    /// 檔案資訊
    /// </summary>
    [JsonProperty("files")]
    public List<FileDetail> MedicalFileDetails { get; set; }
}

public partial class FileDetail
{
    /// <summary>
    /// 檔案名稱
    /// </summary>
    [JsonProperty("fileName")]
    public string FileContent { get; set; }

    /// <summary>
    /// 副檔名
    /// </summary>
    [JsonProperty("fileExtension")]
    public string FileExtension { get; set; }

    /// <summary>
    /// 影像產生時間
    /// </summary>
    [JsonProperty("recordTimestamp")]
    public long MeasureTimestamp { get; set; }
}