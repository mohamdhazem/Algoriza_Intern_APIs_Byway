using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core;
using ByWay.Core.Contracts;
using ByWay.Core.Entities;
using ByWay.Repository.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace ByWay.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationContext _applicationContext;

        public Hashtable _repositories { get; set; }

        public UnitOfWork(ApplicationContext storeContext)
        {
            _repositories = new Hashtable();
            _applicationContext = storeContext;
        }

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
            var entity = typeof(TEntity).Name;

            if (!_repositories.ContainsKey(entity))
            {
                var repository = new GenericRepository<TEntity>(_applicationContext);
                _repositories.Add(entity, repository);
            }

            return _repositories[entity] as IGenericRepository<TEntity>;
        }
        public async Task<int> CompleteAsync()
        {
            return await _applicationContext.SaveChangesAsync();
        }

        public async ValueTask DisposeAsync()
        {
            await _applicationContext.DisposeAsync();
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _applicationContext.Database.BeginTransactionAsync();
        }
    }
}
