using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;
using Microsoft.EntityFrameworkCore;

namespace ByWay.Repository
{
    internal class SpecificationEvaluator<ParentEntity> where ParentEntity : BaseEntity
    {
        public static IQueryable<ParentEntity> GetQuery(IQueryable<ParentEntity> InputQuery, ISpecification<ParentEntity> spec) 
        {

            var query = InputQuery; 

            if (spec.Criteria is not null)
            {
                query = query.Where(spec.Criteria);
            }

            if (spec.OrderBy is not null)
                query = query.OrderBy(spec.OrderBy);

            if (spec.OrderByDesc is not null)
                query = query.OrderByDescending(spec.OrderByDesc);

            if (spec.IsPagination is true)
                query = query.Skip(spec.Skip).Take(spec.Take);

            if (spec.Includes.Count() > 0)
                query = spec.Includes.Aggregate(query, (currentQuery, includeExpression) => currentQuery.Include(includeExpression));
           
            if (spec.IncludeExpressions.Count() > 0)
                query = spec.IncludeExpressions.Aggregate(query, (current, include) => include(current));

            return query;
        }
    }
}
