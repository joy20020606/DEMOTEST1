using System;
using System.Collections.Generic;
using RTWatchM_API.Enums;

namespace RTWatchM_API.Models;

public partial class MedicalFileRecord : ModelBase
{
    /// <summary>
    /// (cardId_measureTime_type)MD5
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 卡號(AES256加密)
    /// </summary>
    public string CardId { get; set; }

    /// <summary>
    /// 群組代碼
    /// </summary>
    public string GroupNo { get; set; }

    /// <summary>
    /// 檢測時間
    /// </summary>
    public long MeasureTimestamp { get; set; }

    /// <summary>
    /// 科別ID
    /// </summary>
    public string? DepartmentId { get; set; } = null;

    /// <summary>
    /// 醫療檢查類型 0:ECG, 1:xray, 2:Ultrasound, 3:EMS(緊急醫療救護)
    /// </summary>
    public MedicalExaminationType Type { get; set; }

    public virtual ICollection<MedicalFileDetail> MedicalFileDetails { get; set; } = new List<MedicalFileDetail>();
}
