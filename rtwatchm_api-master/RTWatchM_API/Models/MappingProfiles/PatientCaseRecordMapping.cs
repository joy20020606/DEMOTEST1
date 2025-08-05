

using AutoMapper;
using Hanson.Common.Utils;
using RTWatchM_API.Contracts;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Models
{
    /// <summary>
    /// AutoMapper 使用的Profile
    /// </summary>
    public partial class MappingProfile : Profile
    {
        private void PatientCaseRecordMapping()
        {
            CreateMap<PatientCaseRecordCreationContract, PatientCaseRecord>();
            CreateMap<PatientCaseRecordUpdateContract, PatientCaseRecord>();
            CreateMap<PatientCaseRecord, PatientCaseRecordContract>();

            CreateMap<PatientCaseRecord, DB.PatientCaseRecord>();
            CreateMap<DB.PatientCaseRecord, PatientCaseRecord>();


        }
    }
}
