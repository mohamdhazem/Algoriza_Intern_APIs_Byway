using ByWay.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace ByWay.APIs.DTOs.CourseDtos
{
    public class CourseCardDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public Level Level { get; set; }
        public decimal Cost { get; set; }
        public int TotalHours { get; set; }
        public int TotalLectures { get; set; }
        public double Rate { get; set; }
        public string InstructorName { get; set; }
        public string CategoryName { get; set; }
    }
}
