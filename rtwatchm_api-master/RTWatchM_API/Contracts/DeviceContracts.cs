using System;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using RTWatchM_API.Enums;

namespace RTWatchM_API.Contracts
{
  /// <summary>
  /// 設備
  /// </summary>
  /// 
  public class DeviceContract
  {
    /// <summary>
    /// MAC 地址
    /// </summary>
    [JsonProperty("mac")]
    public string DeviceId { get; set; }

    /// <summary>
    /// 設備名稱
    /// </summary>
    [JsonProperty("name")]
    public string DeviceName { get; set; }

    /// <summary>
    /// 設備型號
    /// </summary>
    [JsonProperty("deviceType")]
    public DeviceType DeviceType { get; set; }

    ///<summary>
    /// 平台
    /// </summary>
    [JsonProperty("platform")]
    public string Platform { get; set; }

    /// <summary>
    /// 設備狀態
    /// </summary>
    [JsonProperty("enabled")]
    public bool Enabled { get; set; }

    /// <summary>
    /// 更新時間
    /// </summary>
    [JsonProperty("updateTimestamp")]
    public long UpdateTimestamp { get; set; }
  }

  /// <summary>
  /// 設備建立
  /// </summary>
  public class DeviceCreationContract
  {
    /// <summary>
    /// MAC 地址
    /// </summary>
    [Required(ErrorMessage = "MAC 地址為必填")]
    [RegularExpression(@"^([0-9A-Fa-f]{2}[:-]?){5}([0-9A-Fa-f]{2})$", ErrorMessage = "MAC 地址格式錯誤")]
    [JsonProperty("mac")]
    public string DeviceId { get; set; }

    /// <summary>
    /// 設備名稱
    /// </summary>
    [Required(ErrorMessage = "設備名稱為必填")]
    [JsonProperty("name")]
    public string DeviceName { get; set; }

    ///<summary>
    /// 平台
    /// </summary>
    [JsonProperty("platform")]
    public string Platform { get; set; } = null;

    /// <summary>
    /// 設備型號
    /// </summary>
    [Required(ErrorMessage = "設備型號為必填")]
    [EnumDataType(typeof(DeviceType), ErrorMessage = "設備型號錯誤")]
    [JsonProperty("deviceType")]
    public DeviceType DeviceType { get; set; }

    /// <summary>
    /// 設備狀態
    /// </summary>
    [JsonProperty("enabled")]
    public bool Enabled { get; set; } = true;
  }

  /// <summary>
  /// 設備更新
  /// </summary>
  public class DeviceUpdateContract
  {
    /// <summary>
    /// 設備名稱
    /// </summary>
    [Required(ErrorMessage = "設備名稱為必填")]
    [JsonProperty("name")]
    public string DeviceName { get; set; }

    ///<summary>
    /// 平台
    /// </summary>
    [JsonProperty("platform")]
    public string Platform { get; set; } = null;

    /// <summary>
    /// 設備型號
    /// </summary>
    [Required(ErrorMessage = "設備型號為必填")]
    [EnumDataType(typeof(DeviceType), ErrorMessage = "設備型號錯誤")]
    [JsonProperty("deviceType")]
    public DeviceType DeviceType { get; set; }

    /// <summary>
    /// 設備狀態
    /// </summary>
    [JsonProperty("enabled")]
    public bool Enabled { get; set; } = true;
  }
}
