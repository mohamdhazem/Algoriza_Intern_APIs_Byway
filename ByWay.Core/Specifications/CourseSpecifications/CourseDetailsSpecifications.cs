using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Entities;
using ByWay.Core.Specification.Contracts;

namespace ByWay.Core.Specifications.CourseSpecifications
{
    public class CourseDetailsSpecifications : BaseSpecifications<Course>
    {
        public CourseDetailsSpecifications(int id) : base(c => c.Id == id)
        {
            //Includes.Add(c => c.Instructor);
            //Includes.Add(c => c.Contents);
        }


    }
}
