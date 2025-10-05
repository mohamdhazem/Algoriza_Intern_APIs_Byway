using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Contracts
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task AddAsync(T entity);
        Task<T> AddWithSaveAsync(T entity);

        void Update(T entity);
        void Delete(T entity);
        void DeleteRange(ICollection<T> entities);

        public Task SaveAsync();
        Task<T?> GetAsync(int id);
        Task<IReadOnlyList<T>> GetAllAsync();
        Task<IReadOnlyList<TResult>> GetAllAsync<TResult>(Expression<Func<T, TResult>> selector);

        Task<int> GetCountAsync();

        Task<IEnumerable<T>> GetAllWithSpecAsync(ISpecification<T> specifications);
        Task<T?> GetWithSpecAsync(ISpecification<T> specifications);
        Task<TResult?> GetWithSpecAsync<TResult>(ISpecification<T> specifications, Expression<Func<T, TResult>> selector);

        Task<int> GetCountWitSpecAsync(ISpecification<T> specifications);

        Task<IReadOnlyList<TResult>> GetAllWithSpecAsync<TResult>(ISpecification<T> specifications, Expression<Func<T, TResult>> selector);

    }
}
