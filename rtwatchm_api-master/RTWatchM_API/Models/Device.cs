using RTWatchM_API.Enums;

namespace RTWatchM_API.Models
{
  /// <summary>
  /// 設備資料
  /// </summary>
  public class Device : ModelBase
  {
    /// <summary>
    /// 設備 ID
    /// </summary>
    public string DeviceId { get; set; }

    /// <summary>
    /// 設備名稱
    /// </summary>
    public string DeviceName { get; set; }

    /// <summary>
    /// 類別
    /// </summary>
    public DeviceType DeviceType { get; set; }

    /// <summary>
    /// 平台
    /// </summary>
    public string Platform { get; set; } = null;

    /// <summary>
    /// 是否啟用 TRUE:1,FALSE:0
    /// </summary>
    public bool Enabled { get; set; }
  }
}
