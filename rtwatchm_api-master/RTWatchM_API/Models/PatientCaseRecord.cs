
namespace RTWatchM_API.Models;

public partial class PatientCaseRecord : ModelBase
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
    public string? AdmittingDoctor { get; set; } = null!;

    /// <summary>
    /// 結案日
    /// </summary>
    public long? CaseCloseDate { get; set; } = null;

    public virtual MemberRecord IdNavigation { get; set; } = null!;
}
