using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RTWatchM_API.Models;
using System.Linq;
using System.Linq.Expressions;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Services
{
    /// <summary>
    /// PiiRecord 的資料倉儲
    /// </summary>
    public class PiiRecordRepoService : RepoBaseService<DB.PiiRecord, PiiRecord, int>
    {
        private DB.FemetContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="PiiRecordRepoService"/>
        /// </summary>
        /// <param name="context"><see cref="DB.FemetContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public PiiRecordRepoService(DB.FemetContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }


        public override Task<List<PiiRecord>> GetByCondtionAsync(Expression<Func<DB.PiiRecord, bool>> expression)
        {

            return Task.FromResult(_mapper.Map<List<PiiRecord>>(
                _context.PiiRecords
                .Where(expression)
                .AsEnumerable()));
        }

        /// <inheritdoc/>
        public override void Update(PiiRecord entity)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public override void Delete(PiiRecord entity)
        {
            throw new NotImplementedException();
        }

        public override Task<PiiRecord> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}