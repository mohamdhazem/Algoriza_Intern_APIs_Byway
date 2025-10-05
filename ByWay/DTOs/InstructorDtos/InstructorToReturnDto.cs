using ByWay.APIs.Attributes;
using ByWay.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace ByWay.APIs.DTOs.InstructorDtos
{
    public class InstructorToReturnDto
    {
        public string Name { get; set; }
        public double Rate { get; set; }
        public JobTitle JobTitle { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
    }
}
