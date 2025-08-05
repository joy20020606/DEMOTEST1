using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class MedicalFileDetail
{
    /// <summary>
    /// MedicalFileRecordId
    /// </summary>
    public string Id { get; set; } = null!;

    /// <summary>
    /// 影像產生時間
    /// </summary>
    public long MeasureTimestamp { get; set; }

    /// <summary>
    /// 副檔名
    /// </summary>
    public string FileExtension { get; set; } = null!;

    /// <summary>
    /// 檔案原始路徑
    /// </summary>
    public string FilePath { get; set; } = null!;

    /// <summary>
    /// Base64編碼內容
    /// </summary>
    public string FileContent { get; set; } = null!;

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 更新時間
    /// </summary>
    public long UpdateTimestamp { get; set; }

    public virtual MedicalFileRecord IdNavigation { get; set; } = null!;
}
