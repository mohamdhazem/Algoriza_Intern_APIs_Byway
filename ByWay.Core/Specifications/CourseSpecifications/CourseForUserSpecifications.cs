using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Specifications.CourseSpecifications
{
    public class CourseForUserSpecifications : BaseSpecifications<Course>
    {
        public CourseForUserSpecifications(CourseForUserSpecParams specParams) : base (c => 
            
            (string.IsNullOrEmpty(specParams.Search) || c.Name.Contains(specParams.Search)) &&

            (!specParams.Rate.HasValue || Math.Round(c.Rate) == specParams.Rate) &&

            (!specParams.MinLecturesNumber.HasValue || c.Contents.Sum(content => content.LecturesNumber) >= specParams.MinLecturesNumber) &&

            (!specParams.MaxLecturesNumber.HasValue || c.Contents.Sum(content => content.LecturesNumber) <= specParams.MaxLecturesNumber) &&

            (!specParams.MinPrice.HasValue || c.Cost >= specParams.MinPrice) &&

            (!specParams.MaxPrice.HasValue || c.Cost <= specParams.MaxPrice) &&

            (specParams.CategoriesIds == null ? true : false || specParams.CategoriesIds.Contains(c.CategoryId))

        )

        {
            if (specParams.SortType != null)
            {
                switch (specParams.SortType)
                {
                    case Enums.SortingTypes.HighestPrice:
                        AddOrederByDesc(c => c.Cost);
                        break;

                    case Enums.SortingTypes.LowestPrice:
                        AddOrederBy(c => c.Cost);
                        break;

                    case Enums.SortingTypes.Latest:
                        AddOrederByDesc(c => c.Id);
                        break;

                    case Enums.SortingTypes.Oldest:
                        AddOrederBy(c => c.Id);
                        break;

                    default:
                        AddOrederByDesc(c => c.Id);
                        break;
                }
            }
            else
            {
                AddOrederByDesc(c => c.Id);
            }

            ApplyPagination((specParams.PageIndex - 1) * specParams.PageSize, specParams.PageSize);

        }


    }
}
