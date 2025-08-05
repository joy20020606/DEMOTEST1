using AutoMapper;
using Hanson.Common.Utils;
using Microsoft.EntityFrameworkCore;
using RTWatchM_API.Contracts;
using RTWatchM_API.Models;
using RTWatchM_API.Utils;
using System.Linq.Expressions;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Services
{
    /// <summary>
    /// VitalSignLimitType 的資料倉儲
    /// </summary>
    public class VitalSignLimitTypeRepoService : RepoBaseService<DB.VitalSignLimitType, VitalSignLimitType, int>
    {
        private DB.FemetContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="VitalSignLimitTypeRepoService"/>
        /// </summary>
        /// <param name="context"><see cref="DB.FemetContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public VitalSignLimitTypeRepoService(DB.FemetContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <inheritdoc/>
        public override void Update(VitalSignLimitType entity)
        {
            var data = _context.VitalSignLimitTypes.Single(x => x.Id == entity.Id);
            _context.VitalSignLimitTypes.Update(_mapper.Map(entity, data));
        }

        /// <inheritdoc/>
        public override void Delete(VitalSignLimitType entity)
        {
            _context.VitalSignLimitTypes.Remove(_context.VitalSignLimitTypes.Single(x => x.Id == entity.Id));
        }

        /// <inheritdoc/>
        public override Task<VitalSignLimitType> GetByIdAsync(int id)
        {
            return Task.FromResult(_mapper.Map<VitalSignLimitType>(
                _context.VitalSignLimitTypes
                .FirstOrDefault(x => x.Id == id)));
        }
    }
}