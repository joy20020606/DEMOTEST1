using Hanson.Common.Utils;
using Newtonsoft.Json;

namespace RTWatchM_API.Contracts
{
    /// <summary>
    /// PII 資訊
    /// </summary>
    public class PiiRecordContract:ContractBase
    {
        /// <summary>
        ///  會員Id 
        /// </summary>
        [JsonProperty("memberId")] 
        public string MemberId { get; set; }

        /// <summary>
        ///  內容  
        /// </summary>
        [JsonProperty("content")] 
        public string Content { get; set; }
    }
}