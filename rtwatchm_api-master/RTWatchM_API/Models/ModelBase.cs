using AutoMapper.Configuration.Annotations;
using Hanson.Common.Utils;

namespace RTWatchM_API.Models
{
    public class ModelBase
    {
        /// <summary>
        /// 建立時間
        /// </summary>
        public long CreateTimestamp { get; set; } = SystemTime.Now.ToUnixTimestamp();

        /// <summary>
        /// 更新時間
        /// </summary>
        public long UpdateTimestamp { get; set; } = SystemTime.Now.ToUnixTimestamp();

        /// <summary>
        /// 建立時間
        /// </summary>
        public DateTime CreateTime => CreateTimestamp.ToDateTime();

        /// <summary>
        /// 更新時間
        /// </summary>
        public DateTime UpdateTime => UpdateTimestamp.ToDateTime();


    }
}
