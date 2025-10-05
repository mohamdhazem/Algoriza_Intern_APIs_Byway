using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Enums;

namespace ByWay.Core.Entities
{
    public class Instructor : BaseEntity
    {
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public double Rate { get; set; }
        public JobTitle JobTitle { get; set; }
        public string Description { get; set; }

        public ICollection<Course> Courses { get; set; }
    }
}
