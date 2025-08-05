namespace RTWatchM_API.Models
{
  /// <summary>
  /// 設備量測統計View
  /// </summary>
  public class DeviceMeasurementView
  {
    /// <summary>
    /// 設備代碼(Mac Address)
    /// </summary>
    public string DeviceId { get; set; }

    /// <summary>
    /// 設備名稱
    /// </summary>
    public string DeviceName { get; set; }

    /// <summary>
    /// 量測日期
    /// </summary>
    public long MeasureDate { get; set; }

    /// <summary>
    /// 量測時間
    /// </summary>
    public long MeasureTime { get; set; }

    /// <summary>
    /// 量測次數
    /// </summary>
    public int Count { get; set; }
  }
}
