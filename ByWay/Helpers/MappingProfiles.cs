using System.Text.Json;
using AutoMapper;
using ByWay.APIs.DTOs.CourseDtos;
using ByWay.APIs.DTOs.InstructorDtos;
using ByWay.APIs.DTOs.OrderDtos;
using ByWay.Core.Entities;

namespace ByWay.APIs.Helpers
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles() 
        {
            CreateMap<InstructorDto, Instructor>();
            CreateMap<Instructor, InstructorToReturnDto>()
                .ForMember((dest) => dest.ImageUrl, opt => opt.MapFrom<InstructorImageUrlResolver>());

            CreateMap<Instructor, InstructorHomeToReturnDto>();

            CreateMap<Course, CourseDto>()
                .ReverseMap();

            CreateMap<Course, CourseForUpdateDto>()
                .ReverseMap();

            CreateMap<Content, ContentDto>()
                .ReverseMap();

            CreateMap<Course, CourseCardDto>()
                .ForMember((dest) => dest.ImageUrl, opt => opt.MapFrom<CourseCardImageUrlResolver>())
                .ForMember((dest) => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember((dest) => dest.TotalLectures, opt => opt.MapFrom(src => src.Contents.Sum(c => c.LecturesNumber)));

            CreateMap<Course, CourseToReturnDto>()
                .ForMember((dest) => dest.ImageUrl, opt => opt.MapFrom<CourseImageUrlResolver>());

            CreateMap<PaymentDto, Payment>()
                .ReverseMap();

            CreateMap<OrderDto, Order>()
                .ReverseMap();
        }

    }
}
