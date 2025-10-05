namespace ByWay.APIs.DTOs.CourseDtos
{
    public class CourseDetailsWithRelatedDto
    {
        public CourseDetailsDto Course { get; set; }
        public IReadOnlyList<CourseCardDto>? RelatedCourses { get; set; }
    }
}
