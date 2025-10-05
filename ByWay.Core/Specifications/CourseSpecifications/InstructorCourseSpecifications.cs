using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Specifications.CourseSpecifications
{
    public class InstructorCourseSpecifications : BaseSpecifications<Course>
    {
        public InstructorCourseSpecifications(int instructorId) : base(c => c.InstructorId == instructorId)
        {
            Includes.Add(c => c.OrderCourses);
        }
    }
}
