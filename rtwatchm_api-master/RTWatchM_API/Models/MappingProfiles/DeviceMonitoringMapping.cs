using AutoMapper;
using Hanson.Common.Utils;
using RTWatchM_API.Contracts;
using RTWatchM_API.Models;
using RTWatchM_API.Utils;
using System.Diagnostics.Contracts;
using System.Text.RegularExpressions;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Models
{
    /// <summary>
    /// AutoMapper 使用的Profile
    /// </summary>
    public partial class MappingProfile : Profile
    {
        private void DeviceMonitoringMapping()
        {
            CreateMap<DB.DeviceMeasurement, DeviceMeasurement>();
            CreateMap<DB.MeasurementSummary, MeasurementSummary>();
            CreateMap<Device, DeviceStatusContract>();
            CreateMap<DB.DeviceMeasurementView, DeviceMeasurementView>()
                .ForMember(x => x.Count, opt => opt.MapFrom(src => (int)src.Count));
            CreateMap<DeviceMeasurementView, DeviceCountRecordContract>();
        }
    }
}