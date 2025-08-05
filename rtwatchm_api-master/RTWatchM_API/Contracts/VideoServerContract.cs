using Newtonsoft.Json;
using RTWatchM_API.Enums;
using System.ComponentModel;

namespace RTWatchM_API.Contracts
{
    /// <summary>
    /// 廣告資 訊
    /// </summary>
    public class VideoServerContract
    {
        /// <summary>
        /// 播放清單
        /// </summary>
        [JsonProperty("PlayList")]
        public ServerPlayListContract[] PlayList { get; set; }

        /// <summary>
        /// 更新清單
        /// </summary>
        [JsonProperty("RenewList")]
        public ServerRenewListContract[] RenewList { get; set; }
    }

    public class ServerPlayListContract
    {
        /// <summary>
        /// 播放時段 <see cref="TimeSectionCode"/>
        /// </summary>
        [JsonProperty("time_section")]
        public string TimeSection { get; set; }

        /// <summary>
        /// 指定影片開始播放的日期
        /// </summary>
        [JsonProperty("start_date")]
        public string StartDate { get; set; }

        /// <summary>
        /// 指定影片停止播放的日期
        /// </summary>
        [JsonProperty("end_date")]
        public string EndDate { get; set; }

        /// <summary>
        /// 檔案名稱
        /// </summary>
        [JsonProperty("video_file_name")]
        public string VideoFileName { get; set; }

        /// <summary>
        /// 檔案下載連結
        /// </summary>
        [JsonProperty("video_path")]
        public string VideoPath { get; set; }
    }

    public class ServerRenewListContract
    {
        /// <summary>
        /// 下載廣告的Server URL
        /// </summary>
        [JsonProperty("server_ip")]
        public string ServerUrl { get; set; }

        /// <summary>
        /// 廣告檔案名稱
        /// </summary>
        [JsonProperty("video_file_name")]
        public string FileName { get; set; }

        /// <summary>
        /// 檔案檢查碼
        /// </summary>
        [JsonProperty("video_md5")]
        public string Md5 { get; set; }

        /// <summary>
        /// 檔案狀態
        /// Y = 有效 - 須下載檔案
        /// N = 失效 - 須刪除 Local 檔案
        /// </summary>
        [JsonProperty("status")]
        public string Status { get; set; }

        /// <summary>
        /// 指定影片開始播放的日期
        /// </summary>
        [JsonProperty("update_time")]
        public string UpdateTime { get; set; }

    }
}
