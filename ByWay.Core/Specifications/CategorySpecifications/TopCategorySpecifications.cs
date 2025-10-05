using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Specifications.CategorySpecifications
{
    public class TopCategorySpecifications : BaseSpecifications<Category>
    {
        public TopCategorySpecifications() : base()
        {
            AddOrederByDesc(c => c.Courses.Count());
            ApplyPagination(0, 4);
        }

    }
}
