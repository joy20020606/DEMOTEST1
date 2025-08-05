using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Enums;
using System.ComponentModel.DataAnnotations;

namespace RTWatchM_API.Contracts;

/// <summary>
///  MemberRecordUpdate  (輔大專用)
/// </summary>
public partial class MemberRecordFjuUpdateContract
{
    /// <summary>
    /// 身份證字號
    /// </summary>
    [JsonProperty("idNumber")]
    public string? IdNumber { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>
    /// 性別
    /// </summary>
    [JsonProperty("sex")]
    public SexType? Sex { get; set; }

    /// <summary>
    /// 生日
    /// </summary>
    [JsonProperty("birthdayTimestamp")]
    public long BirthdayTimestamp { get; set; }

    /// <summary>
    /// 手機號碼
    /// </summary>
    [JsonProperty("phoneNumber")]
    public string PhoneNumber { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    [JsonProperty("address")]
    public string Address { get; set; }

    /// <summary>
    /// 醫師姓名
    /// </summary>
    [JsonProperty("doctor")]
    [Required(ErrorMessage = "必須提供醫師姓名欄位資訊")]
    public string AdmittingDoctor { get; set; }

    /// <summary>
    /// 收案日
    /// </summary>
    [JsonProperty("caseOpenTimestamp")]
    [Required(ErrorMessage = "必須提供收案日欄位資訊")]
    public long CaseOpenDate { get; set; }

    /// <summary>
    /// 結案日
    /// </summary>
    [JsonProperty("caseCloseTimestamp")]
    public long? CaseCloseDate { get; set; } = null;

    /// <summary>
    /// 更新時間
    /// </summary>
    [JsonIgnore]
    public long UpdateTimestamp { get; set; } = DateTime.Now.ToUnixTimestamp();
}