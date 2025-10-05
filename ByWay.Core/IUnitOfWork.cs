using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Contracts;
using ByWay.Core.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace ByWay.Core
{
    public interface IUnitOfWork
    {
        IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity;
        Task<int> CompleteAsync();

        Task<IDbContextTransaction> BeginTransactionAsync();
    }
}
