using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Specifications.CourseSpecifications
{
    public class RelatedCoursesSpecifications : BaseSpecifications<Course>
    {
        public RelatedCoursesSpecifications(int categoryId, int courseId) : base (c => c.CategoryId == categoryId && c.Id != courseId)
        {
            AddOrederByDesc(c => c.Id);

            ApplyPagination(0, 4);
        }
    }
}
