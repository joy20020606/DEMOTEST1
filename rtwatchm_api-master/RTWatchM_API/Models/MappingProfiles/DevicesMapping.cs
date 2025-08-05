using AutoMapper;
using Hanson.Common.Utils;
using RTWatchM_API.Contracts;
using RTWatchM_API.Enums;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Models
{
    /// <summary>
    /// AutoMapper 使用的Profile
    /// </summary>
    public partial class MappingProfile : Profile
    {
        private void DevicesMapping()
        {
            CreateMap<DB.Device, Device>()
                .ForMember(dest => dest.DeviceType, opt => opt.MapFrom(src => (DeviceType)src.DeviceType));
            CreateMap<Device, DB.Device>()
                .ForMember(dest => dest.DeviceType, opt => opt.MapFrom(src => (int)src.DeviceType));
            CreateMap<Device, DeviceContract>();
            CreateMap<DeviceCreationContract, Device>();
            CreateMap<DeviceUpdateContract, Device>();
        }
    }
}