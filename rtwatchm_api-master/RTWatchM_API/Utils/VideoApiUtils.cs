using Hanson.Common.Utils;
using RTWatchM_API.Contracts;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using System;

namespace RTWatchM_API.Utils
{
    /// <summary>
    /// 資料伺服器 API
    /// </summary>
    internal class VideoApiUtils
    {
        private const string GET_VIDEO_LIST_URL = "api/nursing/vghtc/rtwatch_m/queryVideo";
        private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private readonly string _url;

        /// <summary>
        /// 初始化 <see cref="VideoApiUtils"/>
        /// </summary>
        /// <param name="url"></param>
        public VideoApiUtils(string url)
        {
            _url = url;
        }

        /// <summary>
        /// 取得廣告影音資訊
        /// </summary>
        /// <param name="stationId">站點代碼</param>
        /// <returns><see cref="VideoContract"/></returns>
        public async Task<VideoServerContract> GetVideosAsync(string stationId)
        {
            var value = await PostAsync(HttpUtils.UrlCombine(_url, GET_VIDEO_LIST_URL), $"station_id={stationId}&lst_time=2020-06-18 16:50:57");
            return value.ToJsonDeserialize<VideoServerContract>();
        }

        /// <summary>
        /// API POST 函式
        /// </summary>
        /// <param name="url">request url</param>
        /// <param name="body">post body</param>
        /// <returns></returns>
        private async Task<string> PostAsync(string url, string body)
        {
            string result = string.Empty;
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));

                    HttpContent content = new StringContent(body, Encoding.UTF8, "application/x-www-form-urlencoded");

                    HttpResponseMessage response = await client.PostAsync(url, content);
                    result = await response.Content.ReadAsStringAsync();
                }
                _logger.Info(result);
            }
            catch (Exception error)
            {
                _logger.Warn(error);
            }
            return result;
        }
    }
}
