using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Specifications.CourseSpecifications
{
    public class TopCoursesSpecification : BaseSpecifications<Course>
    {
        public TopCoursesSpecification() : base ()
        {
            AddOrederByDesc(c => c.Rate);

            ApplyPagination(0, 4);
        }
    }
}
