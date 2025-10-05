using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;
using Microsoft.EntityFrameworkCore;

namespace ByWay.Core.Specifications.InstructorSpecifications
{
    public class TopInstructorsWithStudentsSpecification : BaseSpecifications<Instructor>
    {
        public TopInstructorsWithStudentsSpecification()
        {
            AddOrederByDesc(i => i.Rate);

            ApplyPagination(0, 10);
        }
    }
}
