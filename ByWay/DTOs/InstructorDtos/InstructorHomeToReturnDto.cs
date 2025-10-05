using ByWay.Core.Enums;

namespace ByWay.APIs.DTOs.InstructorDtos
{
    public class InstructorHomeToReturnDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Rate { get; set; }
        public JobTitle JobTitle { get; set; }
    }
}
