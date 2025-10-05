using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;
using ByWay.Core.Specifications.InstructorSpecifications;

namespace ByWay.Core.Specifications.CourseSpecifications
{
    public class CoursesCountSpecification : BaseSpecifications<Course>
    {
        public CoursesCountSpecification(CourseDashboardSpecParams specParams) : base(c =>

            (string.IsNullOrEmpty(specParams.Search)) || (c.Name.Contains(specParams.Search)) &&

            (!specParams.CategoryId.HasValue) || (c.CategoryId == specParams.CategoryId)
        )
        {
            
        }

    }
}
