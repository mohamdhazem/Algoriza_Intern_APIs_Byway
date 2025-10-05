using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;

namespace ByWay.Core.Specification.Contracts
{
    public class BaseSpecifications<T> : ISpecification<T> where T : BaseEntity
    {
        public Expression<Func<T, bool>> Criteria { get; set; } = null;
        public List<Expression<Func<T, object>>> Includes { get; set; } = new List<Expression<Func<T, object>>>();
        public List<Func<IQueryable<T>, IQueryable<T>>> IncludeExpressions { get; } = new List<Func<IQueryable<T>, IQueryable<T>>>();
        public Expression<Func<T, object>> OrderBy { get; set; } = null;
        public Expression<Func<T, object>> OrderByDesc { get; set; } = null;

        public int Skip { get; set; }
        public int Take { get; set; }
        public bool IsPagination { get; set; } = false;


        public BaseSpecifications()
        {

        }

        public BaseSpecifications(Expression<Func<T, bool>> CriteriaExpression)
        {
            Criteria = CriteriaExpression; 
        }

        protected void AddOrederBy(Expression<Func<T, object>> orderBy)
        {
            OrderBy = orderBy;
        }

        protected void AddOrederByDesc(Expression<Func<T, object>> orderByDesc)
        {
            OrderByDesc = orderByDesc;
        }

        protected void ApplyPagination(int skip, int take)
        {
            IsPagination = true;
            Skip = skip;
            Take = take;
        }

        protected void AddInclude(Func<IQueryable<T>, IQueryable<T>> includeExpression)
        {
            IncludeExpressions.Add(includeExpression);
        }

    }
}
