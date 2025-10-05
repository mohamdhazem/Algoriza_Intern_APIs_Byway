using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ByWay.Core.Enums;

namespace ByWay.Core.Entities
{
    public class Course : BaseEntity
    {
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public Level Level { get; set; }
        public decimal Cost { get; set; }
        public int TotalHours { get; set; }
        public double Rate { get; set; }
        public string Certification { get; set; }
        public string Description { get; set; }

        [ForeignKey("Instructor")]
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }

        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public ICollection<Content> Contents { get; set; }

        public ICollection<OrderCourse> OrderCourses { get; set; }

        public ICollection<CartCourse> CartCourses { get; set; }


    }
}
