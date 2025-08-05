using AutoMapper;
using Hanson.Common.Utils;
using RTWatchM_API.Contracts;
using RTWatchM_API.Models;
using System.Diagnostics.Contracts;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Models
{
    /// <summary>
    /// AutoMapper 使用的Profile
    /// </summary>
    public partial class MappingProfile : Profile
    {
        private void SettingMapping()
        {
            CreateMap<Setting, SettingContract>();
            CreateMap<DB.Setting, Setting>();
        }
    }
}