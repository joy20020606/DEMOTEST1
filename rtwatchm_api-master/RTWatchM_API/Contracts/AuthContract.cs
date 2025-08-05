using Hanson.Common.Utils;
using Newtonsoft.Json;
using RTWatchM_API.Contracts;

namespace RTWatchM_API.Contracts
{
    public class AuthContract
    {
        /// <summary>
        ///  bearer token
        /// </summary>
        [JsonProperty("token")]
        public string Token { get; set; }

        /// <summary>
        /// refreshToken
        /// </summary>
        [JsonProperty("refreshToken")]
        public string RefreshToken { get; set; }

    }
}
