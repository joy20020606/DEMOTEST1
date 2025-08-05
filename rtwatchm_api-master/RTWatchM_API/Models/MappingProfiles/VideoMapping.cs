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
        private void VideoMapping()
        {
            CreateMap<ServerPlayListContract, PlayListContract>()
                .ForMember(x => x.StartDate, y => y.MapFrom(z => z.StartDate.ToDateTime().ToUnixTimestamp()))
                .ForMember(x => x.EndDate, y => y.MapFrom(z => z.EndDate.ToDateTime().ToUnixTimestamp()));
            CreateMap<ServerRenewListContract, RenewListContract>();

            CreateMap<VideoServerContract, VideoContract>();
        }
    }
}