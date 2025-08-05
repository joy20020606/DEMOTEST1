using AutoMapper;
using Hanson.Common.Utils;
using RTWatchM_API.Contracts;
using RTWatchM_API.Models;
using RTWatchM_API.Utils;
using System.Diagnostics.Contracts;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Models
{
    /// <summary>
    /// AutoMapper 使用的Profile
    /// </summary>
    public partial class MappingProfile : Profile
    {
        private void PiiRecordgMapping()
        {
            CreateMap<PiiRecord, DB.PiiRecord>();
            CreateMap<DB.PiiRecord, PiiRecord>();
            CreateMap<PiiRecordCreationContract, PiiRecord>()
                 .ForMember(x => x.MemberId, y => y.MapFrom(z => CommonUtils.GetHashId(z.CardId, z.GroupNo)));
            CreateMap<PiiRecord, PiiRecordContract>();
        }
    }
}