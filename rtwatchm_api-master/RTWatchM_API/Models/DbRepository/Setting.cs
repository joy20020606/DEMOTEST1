using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class Setting
{
    /// <summary>
    /// 群組代碼
    /// </summary>
    public string GroupNo { get; set; } = null!;

    /// <summary>
    /// 返回首頁的 Timeout ms
    /// </summary>
    public int PageTimeout { get; set; }

    /// <summary>
    /// 授權文件內容
    /// </summary>
    public string LicenseDescription { get; set; } = null!;

    /// <summary>
    /// 建立時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 修改時間
    /// </summary>
    public long UpdateTimestamp { get; set; }
}
