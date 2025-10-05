using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;

namespace ByWay.Core.Specification.Contracts
{
    public interface ISpecification<T> where T : BaseEntity
    {
        public Expression<Func<T, bool>> Criteria { get; set; } 

        public List<Expression<Func<T, object>>> Includes { get; set; }
        public List<Func<IQueryable<T>, IQueryable<T>>> IncludeExpressions { get; }
        public Expression<Func<T, object>> OrderBy { get; set; }
        public Expression<Func<T, object>> OrderByDesc { get; set; }

        public int Skip { get; set; }
        public int Take { get; set; }
        public bool IsPagination { get; set; }
    }
}
