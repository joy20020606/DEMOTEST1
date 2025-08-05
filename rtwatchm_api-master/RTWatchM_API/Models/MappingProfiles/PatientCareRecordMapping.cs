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
        private void PatientCareRecordMapping()
        {
            CreateMap<PatientCareRecord, DB.PatientCareRecord>()
                .ForMember(dest => dest.CardId, opt => opt.MapFrom(src => src.CardId.ToEncryptAES256(Program.GetSecretKey())));
            CreateMap<DB.PatientCareRecord, PatientCareRecord>()
                .ForMember(dest => dest.CardId, opt => opt.MapFrom(src => src.CardId.ToDecryptAES256(Program.GetSecretKey())));
            CreateMap<PatientCareRecord, CareRecordByIdContract>();
        }
    }
}