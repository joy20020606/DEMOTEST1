using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class EmsmedicalRecord
{
    /// <summary>
    /// 自動加號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ERecord.Id
    /// </summary>
    public string RecordId { get; set; } = null!;

    /// <summary>
    /// 藥名
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 用藥單位
    /// </summary>
    public string Unit { get; set; } = null!;

    /// <summary>
    /// 紀錄時間
    /// </summary>
    public long UsedTimestamp { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 更新時間
    /// </summary>
    public long UpdateTimestamp { get; set; }

    public virtual Emsrecord Record { get; set; } = null!;
}
