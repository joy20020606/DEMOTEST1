using Microsoft.AspNetCore.Mvc;

namespace RTWatchM_API.Controllers
{
    /// <summary>
    /// 有關連線狀態偵測的 API
    /// </summary>
    [Route("api/v1/online")]
    [Produces("application/json")]
    public class OnlineController : Controller
    {
        /// <summary>
        /// 是否連線確認使用
        /// </summary>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet]
        public ActionResult Get()
        {
            return Ok();
        }
    }
}
