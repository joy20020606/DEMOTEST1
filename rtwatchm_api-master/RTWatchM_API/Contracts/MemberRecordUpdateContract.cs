using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Enums;
using System.ComponentModel.DataAnnotations;

namespace RTWatchM_API.Contracts;

/// <summary>
///  MemberRecordUpdate
/// </summary>
public partial class MemberRecordUpdateContract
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
    /// 更新時間
    /// </summary>
    [JsonIgnore]
    public long UpdateTimestamp { get; set; } = DateTime.Now.ToUnixTimestamp();
}