namespace RTWatchM_API.Models
{
  /// <summary>
  /// 設備量測統計
  /// </summary>
  public class DeviceMeasurement : ModelBase
  {
    /// <summary>
    /// MD5(DeviceID + MeasureTIme)
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 設備代碼(Mac Address)
    /// </summary>
    public string DeviceId { get; set; }

    /// <summary>
    /// 量測時間
    /// </summary>
    public long MeasureTime { get; set; }
  }
}
