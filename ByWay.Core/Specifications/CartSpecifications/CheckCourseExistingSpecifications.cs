using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Specifications.CartSpecifications
{
    public class CheckCourseExistingSpecifications : BaseSpecifications<CartCourse>
    {
        public CheckCourseExistingSpecifications(int cartId, int courseId) : 
                base (c => c.CartId == cartId && c.CourseId == courseId)
        {
            
        }
    }
}
