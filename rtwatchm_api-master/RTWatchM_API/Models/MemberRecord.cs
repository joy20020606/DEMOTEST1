using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Enums;

namespace RTWatchM_API.Models;

/// <summary>
///  MemberRecord
/// </summary>
public partial class MemberRecord: ModelBase
{
    /// <summary>
    /// ID
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 卡號
    /// </summary>
    public string CardId { get; set; }

    /// <summary>
    /// 會員群組
    /// </summary>
    public string GroupNo { get; set; }

    /// <summary>
    /// 身份證字號
    /// </summary>
    public string IdNumber { get; set; }

    /// <summary>
    /// 加入會員時間
    /// </summary>
    public long JoinTimestamp { get; set; } = DateTime.Now.ToUnixTimestamp();

    /// <summary>
    /// 姓名
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 性別
    /// </summary>
    public SexType Sex { get; set; }

    /// <summary>
    /// 生日
    /// </summary>
    public long BirthdayTimestamp { get; set; }


    /// <summary>
    /// 手機號碼
    /// </summary>
    public string PhoneNumber { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    public string Address { get; set; }


    public PatientCaseRecord? PatientCaseRecord { get; set; } = null;

}