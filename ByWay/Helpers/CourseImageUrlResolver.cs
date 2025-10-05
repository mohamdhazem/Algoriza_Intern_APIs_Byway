using AutoMapper;
using ByWay.APIs.DTOs.CourseDtos;
using ByWay.APIs.DTOs.InstructorDtos;
using ByWay.Core.Entities;

namespace ByWay.APIs.Helpers
{
    public class CourseImageUrlResolver : IValueResolver<Course, CourseToReturnDto, string>
    {
        private readonly IConfiguration configuration;

        public CourseImageUrlResolver(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public string Resolve(Course source, CourseToReturnDto destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.ImageUrl))
                return $"{configuration["BaseUrl"]}/{source.ImageUrl}";
            return string.Empty;
        }
    }
}
