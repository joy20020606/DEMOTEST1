using Newtonsoft.Json;
using RTWatchM_API.Enums;
using System.ComponentModel;

namespace RTWatchM_API.Contracts
{
    /// <summary>
    /// 廣告資 訊
    /// </summary>
    public class VideoContract
    {
        /// <summary>
        /// 播放清單
        /// </summary>
        [JsonProperty("playList")]
        public PlayListContract[] PlayList { get; set; }

        /// <summary>
        /// 更新清單
        /// </summary>
        [JsonProperty("renewList")]
        public RenewListContract[] RenewList { get; set; }
    }

    public class PlayListContract
    {
        /// <summary>
        /// 播放時段 <see cref="TimeSectionCode"/>
        /// </summary>
        [JsonProperty("timeSection")]
        public string TimeSection { get; set; }

        /// <summary>
        /// 指定影片開始播放的日期
        /// </summary>
        [JsonProperty("startDate")]
        public long StartDate { get; set; }

        /// <summary>
        /// 指定影片停止播放的日期
        /// </summary>
        [JsonProperty("endDate")]
        public long EndDate { get; set; }

        /// <summary>
        /// 檔案名稱
        /// </summary>
        [JsonProperty("videoFileName")]
        public string VideoFileName { get; set; }

        /// <summary>
        /// 檔案下載連結
        /// </summary>
        [JsonProperty("videoPath")]
        public string VideoPath { get; set; }
    }

    public class RenewListContract
    {
        /// <summary>
        /// 下載廣告的Server URL
        /// </summary>
        [JsonProperty("serverIp")]
        public string ServerUrl { get; set; }

        /// <summary>
        /// 廣告檔案名稱
        /// </summary>
        [JsonProperty("videoFileName")]
        public string FileName { get; set; }

        /// <summary>
        /// 檔案檢查碼
        /// </summary>
        [JsonProperty("videoMd5")]
        public string Md5 { get; set; }

    }
}
