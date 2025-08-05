using AutoMapper;
using Hanson.Common.Utils;
using RTWatchM_API.Contracts;
using RTWatchM_API.Enums;
using System.Drawing;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Models
{
    /// <summary>
    /// AutoMapper 使用的Profile
    /// </summary>
    public partial class MappingProfile : Profile
    {
        private void MedicalFileRecordMapping()
        {
            CreateMap<DB.MedicalFileRecord, MedicalFileRecord>()
                .ForMember(x => x.CardId, y => y.MapFrom(z => z.CardId.ToDecryptAES256(Program.GetSecretKey())));
            CreateMap<MedicalFileRecord, DB.MedicalFileRecord>()
                .ForMember(x => x.CardId, y => y.MapFrom(z => z.CardId.ToEncryptAES256(Program.GetSecretKey())));
            CreateMap<MedicalFileRecord, MedicalFileRecordByIdContract>()
                .ForMember(x => x.Type, y => y.MapFrom(z => z.Type.GetDescription()));

            CreateMap<DB.MedicalFileDetail, MedicalFileDetail>();
            CreateMap<MedicalFileDetail, DB.MedicalFileDetail>();
            CreateMap<MedicalFileDetail, FileDetail>();
            CreateMap<DB.PatientFileRecord, MedicalFileRecord>()
               .ForMember(x => x.CardId, y => y.MapFrom(z => z.CardId.ToDecryptAES256(Program.GetSecretKey())))
               .ForMember(x => x.MeasureTimestamp, y => y.MapFrom(z => z.RecordTimestamp))
               .ForMember(x => x.MedicalFileDetails, y => y.MapFrom(z => ConvertMedicalFileDetails(z)))
               .ForMember(x => x.Type, y => y.MapFrom(z => ConvertType(z.Type)));


        }
        private ICollection<MedicalFileDetail> ConvertMedicalFileDetails(DB.PatientFileRecord record)
        {
            var value = new MedicalFileDetail
            {
                FileContent = record.FileName,
                FileExtension = record.ExtensionName,
                MeasureTimestamp = record.RecordTimestamp
            };

            return new List<MedicalFileDetail>
            {
                value
            };
        }

        private MedicalExaminationType ConvertType(string type)
        {

            if (Enum.TryParse(type, true, out MedicalExaminationType value))
            {
                return value;
            }
            else
            {
                return MedicalExaminationType.Other;
            }
        }
    }
}