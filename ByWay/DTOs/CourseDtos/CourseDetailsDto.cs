using ByWay.Core.Enums;

namespace ByWay.APIs.DTOs.CourseDtos
{
    public class CourseDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Certification { get; set; }
        public string ImageUrl { get; set; }
        public decimal Cost { get; set; }
        public double Rate { get; set; }
        public int TotalHours { get; set; }
        public int TotalLectures { get; set; }
        public Level Level { get; set; }

        // Category
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryImage { get; set; }


        // Instructor
        public string InstructorName { get; set; }
        public string InstructorImage { get; set; }
        public JobTitle InstructorJobTitle { get; set; }
        public int InstructorStudents { get; set; }
        public int InstructorCourses { get; set; }
        public string InstructorDescription { get; set; }

        // Content
        public List<ContentDto> Contents { get; set; }
    }
}
