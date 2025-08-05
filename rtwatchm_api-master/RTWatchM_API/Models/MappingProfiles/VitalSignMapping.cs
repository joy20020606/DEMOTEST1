extern alias GeoTimeZone;
using AutoMapper;
using Hanson.Common.Utils;
using RTWatchM_API.Contracts;
using RTWatchM_API.Utils;
using DB = RTWatchM_API.Models.DbRepository;
using Geo = GeoTimeZone::Hanson.Common.Utils;

namespace RTWatchM_API.Models
{
    /// <summary>
    /// AutoMapper 使用的Profile
    /// </summary>
    public partial class MappingProfile : Profile
    {
        static NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private void VitalSignMapping()
        {
            CreateMap<DB.VitalSignDetail, Dictionary<string, string>>()
                .ConvertUsing(x => new Dictionary<string, string>
                {
                   { "Key", x.Key },
                   { "Value", x.Value.ToDecryptAES256(Program.GetSecretKey()) }
                });

            CreateMap<Dictionary<string, string>, DB.VitalSignDetail>()
                .ForMember(x => x.Id, y => y.MapFrom((src => src["Id"])))
                .ForMember(x => x.Key, y => y.MapFrom(src => src["Key"]))
                .ForMember(x => x.Value, y => y.MapFrom(src => src["Value"].ToEncryptAES256(Program.GetSecretKey())));

            CreateMap<VitalSignRecord, VitalSignRecordByIdContract>()
                .ForMember(x => x.Timezone, y => y.MapFrom(z => GetTimeZone(z.Longitude, z.Latitude)))
                .ForMember(x => x.VitalSignDict, y => y.MapFrom(z => z.VitalSignDict
                    .ToDictionary(dic => dic["Key"], dic => dic["Value"])));
            CreateMap<VitalSignRecord, VitalSignRecordContract>();
            CreateMap<VitalSignRecordCreationContract, VitalSignRecord>();
            CreateMap<VitalSignRecordUpdateContract, VitalSignRecord>();

            CreateMap<DB.VitalSignRecord, VitalSignRecord>()
                .ForMember(x => x.CardId, y => y.MapFrom(z => z.CardId.ToDecryptAES256(Program.GetSecretKey())))
                .ForMember(x => x.VitalSignDict, y => y.MapFrom(z => z.VitalSignDetails));

            CreateMap<VitalSignRecord, DB.VitalSignRecord>()
                .ForMember(x => x.MemberId, y => y.MapFrom(z => CommonUtils.GetHashId(z.CardId, z.GroupNo)))
                .ForMember(x => x.CardId, y => y.MapFrom(z => z.CardId.ToEncryptAES256(Program.GetSecretKey())))
                .ForMember(x => x.VitalSignDetails, y => y.MapFrom(z => SetIdDictionary(z.CardId, z.GroupNo, z.MeasureTimestamp, z.VitalSignDict)));
        }

        private string? GetTimeZone(double longitude, double latitude)
        {
            try
            {
                if (longitude == 0.0 && latitude == 0.0)
                {
                    return null;
                }
                string? timeZone = Geo.Extension.GetRegion(longitude, latitude);
                return string.IsNullOrEmpty(timeZone) ? null : timeZone.Replace(' ', '_');
            }
            catch (Exception ex)
            {
                _logger.Warn(ex, "GetTimeZone failed for longitude: {Longitude}, latitude: {Latitude}", longitude, latitude);
                return null;
            }
        }

        private ICollection<Dictionary<string, string>> SetIdDictionary(string cardId, string groupNo, long measureTimestamp, ICollection<Dictionary<string, string>> value)
        {
            var id = CommonUtils.GetHashId(cardId, groupNo, measureTimestamp.ToString());
            try
            {
                foreach (var item in value)
                {
                    item.Add("Id", id);
                }
            }
            catch (Exception ex)
            {
                var s = ex.ToString();
            }
            return value;
        }
    }
}