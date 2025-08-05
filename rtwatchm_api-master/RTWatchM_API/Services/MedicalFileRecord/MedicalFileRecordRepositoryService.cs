using AutoMapper;
using Hanson.Common.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using RTWatchM_API.Contracts;
using RTWatchM_API.Models;
using RTWatchM_API.Utils;
using System.Linq.Expressions;
using DB = RTWatchM_API.Models.DbRepository;

namespace RTWatchM_API.Services
{
    /// <summary>
    /// MedicalFileRecord 的資料倉儲
    /// </summary>
    public class MedicalFileRecordRepositoryService : RepoBaseService<DB.PatientFileRecord, MedicalFileRecord, string>
    {
        private DB.FemetContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="MedicalFileRecordRepositoryService"/>
        /// </summary>
        /// <param name="context"><see cref="DB.FemetContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public MedicalFileRecordRepositoryService(DB.FemetContext context, IMapper mapper) : base(context, mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        /// <inheritdoc/>
        public override void Create(MedicalFileRecord entity)
        {
           // _context.MedicalFileRecords.Add(_mapper.Map<DB.PatientFileRecord>(entity));
        }



        /// <inheritdoc/>
        public override void Update(MedicalFileRecord entity)
        {
            //var id = CommonUtils.GetHashId(entity.CardId, entity.MeasureTimestamp.ToString(), entity.Type.ToString());
            //var data = _context.MedicalFileRecords.Single(x => x.Id == entity.Id);
            //_context.MedicalFileRecords.Update(_mapper.Map(entity, data, x => x.Items["Id"] = entity.Id));
        }

        /// <inheritdoc/>
        public override void Delete(MedicalFileRecord entity)
        {
            //_context.MedicalFileRecords.Remove(_context.PatientFileRecords.Single(x => x.Id == entity.Id));
        }

        /// <inheritdoc/>
        public override Task<List<MedicalFileRecord>> GetAllAsync()
        {

            return Task.FromResult(_mapper.Map<List<MedicalFileRecord>>(
                _context.MedicalFileRecords
                .Include(x => x.MedicalFileDetails)
                .AsEnumerable()));
        }

        /// <inheritdoc/>
        public override Task<List<MedicalFileRecord>> GetByCondtionAsync(Expression<Func<DB.PatientFileRecord, bool>> expression)
        {
            var data = _context.PatientFileRecords
                .Where(expression)
                .ToList();

            var mappedData = _mapper.Map<List<MedicalFileRecord>>(data);
            return Task.FromResult(mappedData);
        }

        /// <inheritdoc/>
        public override Task<MedicalFileRecord> GetByIdAsync(string id)
        {
            return Task.FromResult(_mapper.Map<MedicalFileRecord>(
                _context.MedicalFileRecords
                .Include(x => x.MedicalFileDetails)
                .FirstOrDefault(x => x.Id == id)));
        }
    }
}