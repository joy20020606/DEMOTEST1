using Hanson.Common.Utils;

namespace RTWatchM_API.Models
{
    /// <summary>
    /// PII 資訊
    /// </summary>
    public class PiiRecord
    {
        /// <summary>
        /// 流水號
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        ///  會員Id 
        /// </summary>
        public string MemberId { get; set; }

        /// <summary>
        ///  卡片Id 
        /// </summary>
        public string CardId { get; set; }

        /// <summary>
        ///  內容  
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        ///  是否上傳  
        /// </summary>
        public bool IsUpload { get; set; }

        /// <summary>
        ///  建立時間
        /// </summary>
        public long CreateTimestamp { get; set; } = System.DateTime.Now.ToUnixTimestamp();

        /// <summary>
        ///  更新時間
        /// </summary>
        public long UpdateTimestamp { get; set; } = System.DateTime.Now.ToUnixTimestamp();
    }
}