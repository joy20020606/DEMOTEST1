using Hanson.Common.Utils;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using RTWatchM_API.Enums;
using RTWatchM_API.Services;
using RTWatchM_API.Utils;
using System.ComponentModel.DataAnnotations;

namespace RTWatchM_API.Contracts;

/// <summary>
///  MemberRecordCreation
/// </summary>
public partial class MemberRecordCreationContract
{
    /// <summary>
    /// ID
    /// </summary>
    [JsonIgnore]
    public string Id => CommonUtils.GetHashId(CardId, GroupNo);

    /// <summary>
    /// 卡號
    /// </summary>
    [JsonProperty("cardId")]
    [Required(ErrorMessage = "必須提供欄位資訊")]
    public string CardId { get; set; }

    /// <summary>
    /// 會員群組
    /// </summary>
    [JsonProperty("groupNo")]
    [Required(ErrorMessage = "必須提供欄位資訊")]
    public string GroupNo { get; set; }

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
    public SexType Sex { get; set; } = SexType.Unknown;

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
    public string? Address { get; set; }

    /// <summary>
    /// 建檔時間
    /// </summary>
    [JsonIgnore]
    public long CreateTimestamp { get; set; } = DateTime.Now.ToUnixTimestamp();

    /// <summary>
    /// 更新時間
    /// </summary>
    [JsonIgnore]
    public long UpdateTimestamp { get; set; } = DateTime.Now.ToUnixTimestamp();
}