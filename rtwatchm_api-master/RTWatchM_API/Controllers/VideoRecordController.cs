using AutoMapper;
using Hanson.Common.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using RTWatchM_API.Contracts;
using RTWatchM_API.Models;
using RTWatchM_API.Services;
using RTWatchM_API.Utils;
using Microsoft.AspNetCore.Authorization;

namespace RTWatchM_API.Controllers
{
    /// <summary>
    /// 有關 VideoRecord 的 API
    /// </summary>
    [Route("api/v1/video_record")]
    [Produces("application/json")]
    [Authorize]
    public class VideoRecordController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private IRepositoryWrapper _repositoryWrapper;
        private IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="VideoRecordController"/>
        /// </summary>
        /// <param name="repositoryWrapper">資料倉儲(DB Repository)</param>
        /// <param name="mapper">Auto mapper</param>
        /// <param name="configuration">video server 設定內容</param>
        public VideoRecordController(IRepositoryWrapper repositoryWrapper, IMapper mapper, IConfiguration configuration)
        {
            _repositoryWrapper = repositoryWrapper;
            _mapper = mapper;
            _configuration = configuration;
        }

        /// <summary>
        /// 取得廣告影音資訊
        /// </summary>
        /// <returns>回傳<see cref="VideoContract"/>陣列</returns>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [HttpGet("{id}")]
        public async Task<ActionResult<VideoContract>> GetVideosAsync(string id)
        {
            try
            {
                string videoServerUrl = _configuration.GetValue<string>("Video:VideoServerUrl")!;

                VideoApiUtils apiUtils = new VideoApiUtils(videoServerUrl);
                var datas = await apiUtils.GetVideosAsync(id);

                if (datas == null)
                    return NoContent();
                return Ok(_mapper.Map<VideoContract>(datas));
            }
            catch (Exception ex)
            {
                _logger.Warn(ex.Message);
                return NoContent();
            }
        }



    }
}
