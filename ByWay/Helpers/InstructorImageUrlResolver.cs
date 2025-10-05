using AutoMapper;
using ByWay.APIs.DTOs.InstructorDtos;
using ByWay.Core.Entities;

namespace ByWay.APIs.Helpers
{
    public class InstructorImageUrlResolver : IValueResolver<Instructor, InstructorToReturnDto, string>
    {
        private readonly IConfiguration configuration;

        public InstructorImageUrlResolver(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public string Resolve(Instructor source, InstructorToReturnDto destination, string destMember, ResolutionContext context)
        {
            if (!string.IsNullOrEmpty(source.ImageUrl))
                return $"{configuration["BaseUrl"]}/{source.ImageUrl}";
            return string.Empty;
        }
    }
}
