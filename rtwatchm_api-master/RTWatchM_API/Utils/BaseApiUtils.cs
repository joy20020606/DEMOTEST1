using System.Net.Http.Headers;
using System.Net;
using System.Text;
using RTWatchM_API.Contracts;
using Hanson.Common.Utils;

namespace RTWatchM_API.Utils
{
    internal class BaseApiUtils
    {
        protected static NLog.ILogger _logger = NLog.LogManager.GetCurrentClassLogger();

        protected async Task<T> QueryContractAsync<T, TBody>(TBody body, string uri) where TBody : BaseDataContract
        {
            var value = await PostAsync(uri, body.GetParamters());
            return value.ToJsonDeserialize<T>();
        }

        /// <summary>
        /// API POST 函式
        /// </summary>
        /// <param name="url">request url</param>
        /// <param name="body">post body</param>
        /// <returns></returns>
        protected async Task<string> PostAsync(string url, string body)
        {
            _logger.Info(body);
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
