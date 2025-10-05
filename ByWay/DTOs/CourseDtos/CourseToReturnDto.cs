using ByWay.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace ByWay.APIs.DTOs.CourseDtos
{
    public class CourseToReturnDto
    {
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public Level Level { get; set; }
        public decimal Cost { get; set; }
        public int TotalHours { get; set; }
        public double Rate { get; set; }
        public string Certification { get; set; }
        public string Description { get; set; }
        public int InstructorId { get; set; }
        public int CategoryId { get; set; }
        public List<ContentDto> Contents { get; set; } = new();
    }
}
