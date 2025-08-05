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
        private void VitalSignLimitRecordMapping()
        {
            CreateMap<DB.VitalSignLimitRecord, VitalSignLimitRecord>()
                .ForMember(x => x.CardId, y => y.MapFrom(z => z.CardId.ToDecryptAES256(Program.GetSecretKey())));
            CreateMap<VitalSignLimitRecord, DB.VitalSignLimitRecord>()
                .ForMember(x => x.CardId, y => y.MapFrom(z => z.CardId.ToEncryptAES256(Program.GetSecretKey()))); ;
            CreateMap<VitalSignLimitRecord, VitalSignLimitContract>();
            CreateMap<VitalSignLimitType, VitalSignLimitRecord>();
            CreateMap<VitalSignLimitCreationContract, VitalSignLimitRecord>();
            CreateMap<VitalSignLimitRecord, VitalSignLimitBaseContract>();
        }
    }
}