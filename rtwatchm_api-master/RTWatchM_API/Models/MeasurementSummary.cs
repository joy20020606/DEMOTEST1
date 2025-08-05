using RTWatchM_API.Enums;

namespace RTWatchM_API.Models
{
	/// <summary>
	/// 設備量測統計
	/// </summary>
	public class MeasurementSummary : ModelBase
	{
		/// <summary>
		/// MD5(DeviceID + MeasureDate)
		/// </summary>
		public string Id { get; set; }

		/// <summary>
		/// 設備代碼
		/// </summary>
		public string DeviceId { get; set; }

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
