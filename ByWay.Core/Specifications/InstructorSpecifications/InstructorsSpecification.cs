using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Specifications.InstructorSpecifications
{
    public class InstructorsSpecification : BaseSpecifications<Instructor>
    {
        public InstructorsSpecification(InstructorSpecParams specParams) : base (i =>

            (string.IsNullOrEmpty(specParams.Search) || i.Name.Contains(specParams.Search)) &&

            (!specParams.JobTitle.HasValue || i.JobTitle == specParams.JobTitle)
        )
        {
            if (specParams.RateSort == true)
                AddOrederByDesc(i => i.Rate);

            ApplyPagination((specParams.PageIndex - 1) * specParams.PageSize, specParams.PageSize);
        }

        // check on sort 
        
        // check on 
    }
}
