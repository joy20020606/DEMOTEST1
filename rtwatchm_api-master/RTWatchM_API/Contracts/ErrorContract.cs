using Newtonsoft.Json;

namespace RTWatchM_API.Contracts
{
    /// <summary>
    /// Error 錯誤訊息
    /// </summary>
    public class ErrorContract
    {

        /// <summary>
        /// 建構 <see cref="ErrorContract"/>
        /// </summary>
        /// <param name="code"> <see cref="StatusCodes"/> 相關代碼</param>
        /// <param name="message">錯誤訊息</param>
        public ErrorContract(int code,string message)
        {
            Code = code;
            Message = message;
        }

        [JsonProperty("code")]
        public int Code { get; private set; }

        [JsonProperty("message")]
        public string Message { get;  private set; }
    }
}
