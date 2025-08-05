using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Enums;
using RTWatchM_API.Utils;
using System.Text.RegularExpressions;

namespace RTWatchM_API.Contracts;

public partial class VitalSignRecordCreationContract
{
    /// <summary>
    /// ID
    /// </summary>
    [JsonIgnore]
    public string Id => CommonUtils.GetHashId(CardId,GroupNo,MeasureTimestamp.ToString());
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
    /// 量測時間
    /// </summary>
    [JsonProperty("measureTimestamp")]
    public long MeasureTimestamp { get; set; }

    /// <summary>
    /// 生理訊號量測型別
    /// </summary>
    [JsonProperty("vitalSignType")]
    public VitalSignType VitalSignType { get; set; }

    /// <summary>
    /// 生理量測設備
    /// </summary>
    [JsonProperty("deviceCode")]
    public DeviceCode DeviceCode { get; set; }

    /// <summary>
    /// 上傳電腦的 IP
    /// </summary>
    [JsonProperty("macAddress")]
    public string MacAddress { get; set; }

    /// <summary>
    /// 緯度
    /// </summary>
    [JsonProperty("latitude")]
    public double Latitude { get; set; }
    /// <summary>
    /// 經度
    /// </summary>
    [JsonProperty("longitude")]
    public double Longitude { get; set; }

    /// <summary>
    /// 照護記錄
    /// </summary>
    [JsonProperty("remark")]
    public string? Remark { get; set; }


    /// <summary>
    /// 量測生理資料
    /// </summary>
    [JsonProperty("vitalSignDetails")]
    public ICollection<Dictionary<string, string>> VitalSignDict { get; set; }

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