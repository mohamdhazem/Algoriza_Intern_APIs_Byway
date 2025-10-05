using System.ComponentModel.DataAnnotations;
using ByWay.APIs.Attributes;
using ByWay.Core.Enums;

namespace ByWay.APIs.DTOs.InstructorDtos
{
    public class InstructorDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Rate is required")]
        [Range(0, 5, ErrorMessage = "Rate must be between 0 and 5")]
        public double Rate { get; set; }

        [Required(ErrorMessage = "Job title is required")]
        [ValidEnumValue<JobTitle>]
        public JobTitle JobTitle { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(1000, MinimumLength = 20, ErrorMessage = "Description must be between 20 and 1000 characters")]
        public string Description { get; set; }

        public IFormFile? PictureFile { get; set; }
    }
}
