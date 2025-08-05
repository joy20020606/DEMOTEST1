using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class SportCode
{
    /// <summary>
    /// 代碼 S:一般使用
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 量測名稱
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 量測別名
    /// </summary>
    public string? Alias { get; set; }

    /// <summary>
    /// 備註
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 修改時間
    /// </summary>
    public long UpdateTimestamp { get; set; }
}
