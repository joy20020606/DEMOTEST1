using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Enums;

namespace RTWatchM_API.Contracts;

/// <summary>
///  PatientCaseRecord
/// </summary>
public partial class PatientCaseRecordContract : ContractBase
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
    /// 醫師姓名
    /// </summary>
    [JsonProperty("doctor")]
    public string AdmittingDoctor { get; set; }

    /// <summary>
    /// 收案日
    /// </summary>
    [JsonProperty("caseTimestamp")]
    public long CaseOpenDate { get; set; }


}