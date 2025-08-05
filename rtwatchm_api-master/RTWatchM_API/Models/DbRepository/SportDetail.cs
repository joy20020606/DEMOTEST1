using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class SportDetail
{
    /// <summary>
    /// Sport Id(MD5)
    /// </summary>
    public string Id { get; set; } = null!;

    /// <summary>
    /// 運動代碼
    /// </summary>
    public string Key { get; set; } = null!;

    /// <summary>
    /// 量測數值(AES256加密)
    /// </summary>
    public string Value { get; set; } = null!;

    public virtual SportRecord IdNavigation { get; set; } = null!;
}
