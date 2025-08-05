using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using RTWatchM_API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RTWatchM_API.Services
{
    public abstract class RepoReadOnlyBaseService<TSource, TDestination, TId> : IRepositoryReadOnlyService< TSource, TDestination, TId>
        where TSource : class, new()
         where TDestination : class, new()
    {
        private DbContext _context;
        private readonly IMapper _mapper;

        /// <summary>
        /// 初始化 <see cref="RepoBaseService{TSource,TDestination,TId}"/>
        /// </summary>
        /// <param name="context"><see cref="DbContext"/></param>
        /// <param name="mapper">Auto mapper</param>
        public RepoReadOnlyBaseService(DbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }


        public virtual Task<List<TDestination>> GetAllAsync()
        {
            return Task.FromResult(_mapper.Map<List<TDestination>>(_context.Set<TSource>()));
        }

        public virtual Task<List<TDestination>> GetByCondtionAsync(Expression<Func<TSource, bool>> expression)
        {
            return Task.FromResult(_mapper.Map<List<TDestination>>(_context.Set<TSource>().Where(expression).AsEnumerable()));
        }

        public abstract Task<TDestination> GetByIdAsync(TId id);


        public virtual async Task<bool> IsExistAsync(TId id)
        {
            return await _context.Set<TSource>().FindAsync(id) != default;
        }

        public virtual Task<List<TDestination>> GetAllBySortAsync(string columnName, bool isAsc)
        {
            var values = _context.Set<TSource>().AsQueryable();
            if (!string.IsNullOrEmpty(columnName))
                values = isAsc ? values.OrderBy(e => EF.Property<object>(e, columnName)) : values.OrderByDescending(e => EF.Property<object>(e, columnName));
            return Task.FromResult(_mapper.Map<List<TDestination>>(values)); 
        }

    }
}