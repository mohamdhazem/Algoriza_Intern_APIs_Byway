using ByWay.Core.Enums;

namespace ByWay.APIs.DTOs.InstructorDtos
{
    public class TopInstructorsDto
    {
        public string Name { get; set; }
        public JobTitle JobTitle { get; set; }
        public double Rate { get; set; }
        public string ImageUrl { get; set; }
        public int StudentsNumber { get; set; }
    }
}
