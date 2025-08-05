using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class Emsrecord
{
    /// <summary>
    /// MD5(IdNumber,RecordTimestamp)
    /// </summary>
    public string Id { get; set; } = null!;

    /// <summary>
    /// 救護 temsis id
    /// </summary>
    public string? Tid { get; set; }

    /// <summary>
    /// IdNumber代碼(AES256加密)
    /// </summary>
    public string IdNumber { get; set; } = null!;

    /// <summary>
    /// MD5(IdNumber)
    /// </summary>
    public string IdNumberHash { get; set; } = null!;

    /// <summary>
    /// 紀錄時間
    /// </summary>
    public long RecordTimestamp { get; set; }

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 更新時間
    /// </summary>
    public long UpdateTimestamp { get; set; }

    public virtual ICollection<EmsfileRecord> EmsfileRecords { get; set; } = new List<EmsfileRecord>();

    public virtual ICollection<EmsmedicalRecord> EmsmedicalRecords { get; set; } = new List<EmsmedicalRecord>();

    public virtual ICollection<EmsrecordDetail> EmsrecordDetails { get; set; } = new List<EmsrecordDetail>();
}
