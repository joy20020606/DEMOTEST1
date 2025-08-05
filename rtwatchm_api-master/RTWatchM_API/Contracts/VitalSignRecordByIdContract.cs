using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Enums;

namespace RTWatchM_API.Contracts;

public partial class VitalSignRecordByIdContract : ContractBase
{
    /// <summary>
    /// CardId &amp; MeasureTime hash 內容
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
    /// 量測時間
    /// </summary>
    [JsonProperty("measureTimestamp")]
    public long MeasureTimestamp { get; set; }

    /// <summary>
    /// 身分證號
    /// </summary>
    [JsonProperty("idNumber")]
    public string IdNumber { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    [JsonProperty("name")]
    public string Name { get; set; }

    /// <summary>
    /// 生日
    /// </summary>
    [JsonProperty("birthdayTimestamp")]
    public long BirthdayTimestamp { get; set; }

    /// <summary>
    /// 上傳電腦的 MacAddress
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
    /// 時區
    /// </summary>
    [JsonProperty("timezone")]
    public string? Timezone { get; set; }

    /// <summary>
    /// 照護記錄
    /// </summary>
    [JsonProperty("remark")]
    public string Remark { get; set; }

    /// <summary>
    /// 量測生理資料
    /// <para>0001=收縮壓,0002=舒張壓,0003=脈博,0004=呼吸,0005=體溫,0006=體重,0007=BMI,0008=身體,0016=血糖,0019=血氧,0031=體溫類型,0032=量測模式,B001=0:一般人|2:運動員(Tanita),B002=0:女性|1:男性(Tanita),B003=年紀(Tanita),B004=身高(Tanita),B005=體重(Tanita),B006=淨重(Tanita),B007=體脂率(Tanita),B008=體脂肪重量(Tanita),B009=除脂肪重量(Tanita),B010=肌肉重量(Tanita),B011=未知(Tanita),B012=骨頭重量(Tanita),B013=水重量(Tanita),B014=水重率(Tanita),B015=BMI(Tanita),B016=理想體重(Tanita),B017=肥胖程度(Tanita),B018=內臟脂肪指數(Tanita),B019=新陳代謝(kj)(Tanita),B020=新陳代謝(KCal)(Tanita),B021=測理想體脂肪率(Tanita),B022=體內年齡(Tanita),B023=生物阻抗值(6.25Khz)(Tanita),B024=未知(Tanita),B025=生物阻抗值(50Khz),B026=未知(Tanita),B027=未知(Tanita)</para>
    /// </summary>
    [JsonProperty("vitalSignDetails")]
    public Dictionary<string, string> VitalSignDict { get; set; }
}