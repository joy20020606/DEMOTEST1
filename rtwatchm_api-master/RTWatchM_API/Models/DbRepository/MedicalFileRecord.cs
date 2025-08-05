using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class MedicalFileRecord
{
    /// <summary>
    /// (cardId_measureTime_type)MD5
    /// </summary>
    public string Id { get; set; } = null!;

    /// <summary>
    /// 卡號(AES256加密)
    /// </summary>
    public string CardId { get; set; } = null!;

    /// <summary>
    /// 群組代碼
    /// </summary>
    public string GroupNo { get; set; } = null!;

    /// <summary>
    /// 檢測時間
    /// </summary>
    public long MeasureTimestamp { get; set; }

    /// <summary>
    /// 科別ID
    /// </summary>
    public string? DepartmentId { get; set; }

    /// <summary>
    /// 醫療檢查類型 0:ECG, 1:xray, 2:Ultrasound, 3:EMR(緊急醫療救護), 4:BODYCOMP(身體組成)
    /// </summary>
    public int Type { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 修改時間
    /// </summary>
    public long UpdateTimestamp { get; set; }

    public virtual ICollection<MedicalFileDetail> MedicalFileDetails { get; set; } = new List<MedicalFileDetail>();
}
