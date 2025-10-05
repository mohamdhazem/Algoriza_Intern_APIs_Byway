using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ByWay.Core.Entities
{
    public class Cart : BaseEntity
    {
        public string UserId { get; set; }

        public ICollection<CartCourse> CartCourses { get; set; }
    }
}
