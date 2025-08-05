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
        private void AccountMapping()
        {
            CreateMap<Account, DB.Account>()
             .ForMember(x => x.Account1, y => y.MapFrom(z => z.AccountName));
            CreateMap<DB.Account, Account>()
                .ForMember(x => x.AccountName, y => y.MapFrom(z => z.Account1));

            CreateMap<AccountContract, Account>();
            CreateMap<Account, AccountContract>()
              .ForMember(x => x.Account, y => y.MapFrom(z => z.AccountName.ToDecryptAES256(Program.GetSecretKey())))
              .ForMember(x => x.Name, y => y.MapFrom(z => z.Name.ToDecryptAES256(Program.GetSecretKey())));
            CreateMap<AccountCreationContract, Account>()
                .ForMember(x => x.Id, y => y.MapFrom(z => z.Account.ToLower().ToMD5()))
                .ForMember(x => x.AccountName, y => y.MapFrom(z => z.Account.ToEncryptAES256(Program.GetSecretKey())))
                .ForMember(x => x.Password, y => y.MapFrom(z => z.Password.ToMD5()))
                .ForMember(x => x.Name, y => y.MapFrom(z => z.Name.ToEncryptAES256(Program.GetSecretKey())));

        }
    }
}