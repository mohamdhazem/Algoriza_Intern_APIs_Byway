using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Contracts;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;
using ByWay.Repository.Data;
using Microsoft.EntityFrameworkCore;

namespace ByWay.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly ApplicationContext _applicationContext;

        public GenericRepository(ApplicationContext applicationContext)
        {
            _applicationContext = applicationContext;
        }

        public async Task AddAsync(T entity)
        {
            await _applicationContext.Set<T>().AddAsync(entity);
        }
        public async Task<T> AddWithSaveAsync(T entity)
        {
            await _applicationContext.Set<T>().AddAsync(entity);
            await _applicationContext.SaveChangesAsync();

            return entity;
        }
        public async Task SaveAsync()
        {
            await _applicationContext.SaveChangesAsync();
        }

        public void Update(T entity)
        {
            _applicationContext.Set<T>().Update(entity);
        }

        public void Delete(T entity)
        {
            _applicationContext.Set<T>().Remove(entity);
        }

        public void DeleteRange(ICollection<T> entities)
        {
            _applicationContext.Set<T>().RemoveRange(entities);
        }

        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            return await _applicationContext.Set<T>().ToListAsync();
        }

        public async Task<IReadOnlyList<TResult>> GetAllAsync<TResult>(Expression<Func<T, TResult>> selector)
        {
            return await _applicationContext.Set<T>().Select(selector).ToListAsync();
        }

        public async Task<int> GetCountAsync()
        {
            return await _applicationContext.Set<T>().CountAsync();
        }

        public async Task<T?> GetAsync(int id)
        {
            return await _applicationContext.Set<T>().FindAsync(id);
        }

        public async Task<IEnumerable<T>> GetAllWithSpecAsync(ISpecification<T> specifications)
        {
            return await ApplyEvaluation(specifications).ToListAsync();
        }

        public async Task<T?> GetWithSpecAsync(ISpecification<T> specifications)
        {
            return await ApplyEvaluation(specifications).FirstOrDefaultAsync();
        }
        public async Task<TResult?> GetWithSpecAsync<TResult>(ISpecification<T> specifications, Expression<Func<T, TResult>> selector)
        {
            return await ApplyEvaluation(specifications).Select(selector).FirstOrDefaultAsync();
        }

        public async Task<int> GetCountWitSpecAsync(ISpecification<T> specifications)
        {
            return await ApplyEvaluation(specifications).CountAsync();
        }

        public async Task<IReadOnlyList<TResult>> GetAllWithSpecAsync<TResult>(ISpecification<T> specifications, Expression<Func<T, TResult>> selector)
        {
            return await ApplyEvaluation(specifications).Select(selector).ToListAsync();
        }


        public IQueryable<T> ApplyEvaluation(ISpecification<T> specification)
        {
            return SpecificationEvaluator<T>.GetQuery(_applicationContext.Set<T>(), specification);
        }


    }
}
