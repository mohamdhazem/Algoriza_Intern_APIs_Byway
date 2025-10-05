using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Specifications.InstructorSpecifications
{
    public class InstructorsCountSpecification : BaseSpecifications<Instructor>
    {
        public InstructorsCountSpecification(InstructorSpecParams specParams) : base(b =>

            (string.IsNullOrEmpty(specParams.Search) || b.Name.Contains(specParams.Search)) &&

            (!specParams.JobTitle.HasValue || b.JobTitle == specParams.JobTitle)
        )
        {
            
        }
    }
}
