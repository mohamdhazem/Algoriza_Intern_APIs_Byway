using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Specifications.OrderSpecifications
{
    public class OrderCourseSpecicfications : BaseSpecifications<OrderCourse>
    {
        public OrderCourseSpecicfications(int courseId) : base (o => o.CourseId == courseId)
        {
            
        }
    }
}
