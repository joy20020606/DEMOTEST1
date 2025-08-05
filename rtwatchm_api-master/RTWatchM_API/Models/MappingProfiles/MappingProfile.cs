using AutoMapper;
using Hanson.Common.Utils;
using Newtonsoft.Json.Linq;
using RTWatchM_API.Contracts;
using RTWatchM_API.Utils;
using System.Reflection;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Models
{
    /// <summary>
    /// AutoMapper 使用的Profile
    /// </summary>
    public partial class MappingProfile : Profile
    {
        /// <summary>
        /// 初始化 <see cref="MappingProfile"/>
        /// </summary>
        public MappingProfile()
        {
            AccountMapping();
            RefreshTokenMapping();
            MemberRecordMapping();
            PatientCaseRecordMapping();
            VitalSignMapping();
            SettingMapping();
            PiiRecordgMapping();
            VideoMapping();
            VitalSignLimitRecordMapping();
            VitalSignLimitTypeMapping();
            DevicesMapping();
            DeviceMonitoringMapping();
            MedicalFileRecordMapping();
            PatientCareRecordMapping();
        }
    }
}