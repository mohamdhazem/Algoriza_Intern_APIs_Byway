using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Specifications.CourseSpecifications
{
    public class CourseForDashboardSpecification : BaseSpecifications<Course>
    {
        public CourseForDashboardSpecification(CourseDashboardSpecParams specParams) : base (c => 
            
            (string.IsNullOrEmpty(specParams.Search) || c.Name.Contains(specParams.Search)) &&

            (!specParams.CategoryId.HasValue || c.CategoryId == specParams.CategoryId)
        )
        {
            if (specParams.RateSort == true)
                AddOrederByDesc(i => i.Rate);

            ApplyPagination((specParams.PageIndex - 1) * specParams.PageSize, specParams.PageSize);
        }

        

    }
}
