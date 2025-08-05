using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Enums;

namespace RTWatchM_API.Contracts;

/// <summary>
///  MemberRecord
/// </summary>
public partial class MemberRecordContract: ContractBase
{
    /// <summary>
    /// ID
    /// </summary>
    [JsonProperty("id")]
    public string Id { get; set; }

    /// <summary>
    /// 卡號
    /// </summary>
    [JsonProperty("cardId")]
    public string CardId { get; set; }

    /// <summary>
    /// 會員群組
    /// </summary>
    [JsonProperty("groupNo")]
    public string GroupNo { get; set; }

    /// <summary>
    /// 身份證字號
    /// </summary>
    [JsonProperty("idNumber")]
    public string IdNumber { get; set; }

    /// <summary>
    /// 加入會員時間
    /// </summary>
    [JsonProperty("joinTimestamp")]
    public long JoinTimestamp { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    [JsonProperty("name")]
    public string Name { get; set; }

    /// <summary>
    /// 性別
    /// </summary>
    [JsonProperty("sex")]
    public SexType Sex { get; set; }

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
    /// 收案日
    /// </summary>
    [JsonProperty("caseStart")]
    public long CaseStart { get; set; }

    /// <summary>
    /// 醫師姓名
    /// </summary>
    [JsonProperty("doctor")]
    public string Doctor { get; set; }

    /// <summary>
    /// 結案日
    /// </summary>
    [JsonProperty("caseEnd")]
    public long CaseEnd { get; set; }


}