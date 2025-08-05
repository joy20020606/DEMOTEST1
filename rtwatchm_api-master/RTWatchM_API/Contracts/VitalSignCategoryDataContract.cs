using Hanson.Common.Utils;
using Newtonsoft.Json;

namespace RTWatchM_API.Contracts
{
    /// <summary>
    /// PII 資訊
    /// </summary>
    public class VitalSignCategoryDataContract
    {
        /// <summary>
        /// 資料類型：blood, bloodSugar, bloodPressure 等
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 測量時間戳記 (Unix Timestamp ms)
        /// </summary>
        public long MeasureTimestamp { get; set; }

        public Dictionary<string, string?> VitalSignDict { get; set; }
    }
}