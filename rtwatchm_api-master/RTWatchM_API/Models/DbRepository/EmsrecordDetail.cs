using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class EmsrecordDetail
{
    /// <summary>
    /// 自動加號
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ERecords.Id
    /// </summary>
    public string RecordId { get; set; } = null!;

    /// <summary>
    /// 問卷Key
    /// </summary>
    public string Key { get; set; } = null!;

    /// <summary>
    /// 參數值
    /// </summary>
    public string? Value { get; set; }

    /// <summary>
    /// 是否勾選 或是 勾選 Y
    /// </summary>
    public bool State { get; set; }

    /// <summary>
    /// 是否勾選 N
    /// </summary>
    public bool StateN { get; set; }

    public virtual Emsrecord Record { get; set; } = null!;
}
