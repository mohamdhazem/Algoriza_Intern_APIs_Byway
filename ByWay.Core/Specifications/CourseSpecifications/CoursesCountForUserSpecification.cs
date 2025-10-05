using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Specifications.CourseSpecifications
{
    public class CoursesCountForUserSpecification : BaseSpecifications<Course>
    {
        public CoursesCountForUserSpecification(CourseForUserSpecParams specParams) : base(c =>

            (string.IsNullOrEmpty(specParams.Search) || c.Name.Contains(specParams.Search)) &&

            (!specParams.Rate.HasValue || c.Rate == specParams.Rate) &&

            (!specParams.MinLecturesNumber.HasValue || c.Contents.Sum(content => content.LecturesNumber) >= specParams.MinLecturesNumber) &&

            (!specParams.MaxLecturesNumber.HasValue || c.Contents.Sum(content => content.LecturesNumber) <= specParams.MaxLecturesNumber) &&

            (!specParams.MinPrice.HasValue || c.Cost >= specParams.MinPrice) &&

            (!specParams.MaxPrice.HasValue || c.Cost <= specParams.MaxPrice) &&

            (specParams.CategoriesIds == null ? true : false || specParams.CategoriesIds.Contains(c.CategoryId))

        )
        {

        }
    }
}
