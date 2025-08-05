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
        private void MemberRecordMapping()
        {
            CreateMap<MemberRecordFjuCreationContract, MemberRecord>();
            CreateMap<MemberRecordFjuCreationContract, PatientCaseRecord>();

            CreateMap<MemberRecordFjuUpdateContract, MemberRecord>();
            CreateMap<MemberRecordFjuUpdateContract, PatientCaseRecord>();

            CreateMap<MemberRecordCreationContract, MemberRecord>();
            CreateMap<MemberRecordUpdateContract, MemberRecord>();
            CreateMap<MemberRecord, MemberRecordContract>()
                 .ForMember(x => x.Doctor, y => y.MapFrom(z => z.PatientCaseRecord.AdmittingDoctor))
                 .ForMember(x => x.CaseStart, y => y.MapFrom(z => z.PatientCaseRecord.CaseOpenDate))
                 .ForMember(x => x.CaseEnd, y => y.MapFrom(z => z.PatientCaseRecord.CaseCloseDate));

            CreateMap<MemberRecord, DB.MemberRecord>()
             .ForMember(x => x.CardId, y => y.MapFrom(z => z.CardId.ToEncryptAES256(Program.GetSecretKey())))
             .ForMember(x => x.IdNumber, y => y.MapFrom(z => z.IdNumber.ToEncryptAES256(Program.GetSecretKey())))
             .ForMember(x => x.PhoneNumber, y => y.MapFrom(z => z.PhoneNumber.ToEncryptAES256(Program.GetSecretKey())))
             .ForMember(x => x.Name, y => y.MapFrom(z => z.Name.ToEncryptAES256(Program.GetSecretKey())));
            
            CreateMap<DB.MemberRecord, MemberRecord>()
                .ForMember(x => x.CardId, y => y.MapFrom(z => z.CardId.ToDecryptAES256(Program.GetSecretKey())))
                .ForMember(x => x.IdNumber, y => y.MapFrom(z => z.IdNumber.ToDecryptAES256(Program.GetSecretKey())))
                .ForMember(x => x.PhoneNumber, y => y.MapFrom(z => z.PhoneNumber.ToDecryptAES256(Program.GetSecretKey())))
                .ForMember(x => x.Name, y => y.MapFrom(z => z.Name.ToDecryptAES256(Program.GetSecretKey())));
        }
    }
}