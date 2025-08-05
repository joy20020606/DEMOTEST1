using Hanson.Common.Utils;

namespace RTWatchM_API.Models;

public partial class MedicalFileDetail : ModelBase
{
    /// <summary>
    /// MedicalFileRecordId
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 影像產生時間
    /// </summary>
    public long MeasureTimestamp { get; set; }

    /// <summary>
    /// 副檔名
    /// </summary>
    public string FileExtension { get; set; }

    /// <summary>
    /// 檔案原始路徑
    /// </summary>
    public string FilePath { get; set; }

    /// <summary>
    /// Base64編碼內容
    /// </summary>
    public string FileContent { get; set; }
}
