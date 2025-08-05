using System;
using System.Collections.Generic;

namespace RTWatchM_API.Models.DbRepository;

public partial class PatientCaseRecord
{
    /// <summary>
    /// MD5(CardId,GroupNo)
    /// </summary>
    public string Id { get; set; } = null!;

    /// <summary>
    /// 收案日
    /// </summary>
    public long? CaseOpenDate { get; set; }

    /// <summary>
    /// 收案醫生
    /// </summary>
    public string? AdmittingDoctor { get; set; }

    /// <summary>
    /// 結案日
    /// </summary>
    public long? CaseCloseDate { get; set; }

    /// <summary>
    /// 創建時間
    /// </summary>
    public long CreateTimestamp { get; set; }

    /// <summary>
    /// 更新時間
    /// </summary>
    public long UpdateTimestamp { get; set; }

    public virtual MemberRecord IdNavigation { get; set; } = null!;
}
