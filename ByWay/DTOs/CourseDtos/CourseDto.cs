using ByWay.Core.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace ByWay.APIs.DTOs.CourseDtos
{
    public class CourseDto
    {
        [Required(ErrorMessage = "Course name is required")]
        [StringLength(100, ErrorMessage = "Name can't be longer than 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "ImageFile is required")]
        public IFormFile ImageFile { get; set; }

        [Required(ErrorMessage = "Level is required")]
        public Level Level { get; set; }

        [Required(ErrorMessage = "Cost is required")]
        [Range(0, 10000, ErrorMessage = "Cost must be between 0 and 10,000")]
        public decimal Cost { get; set; }

        [Required(ErrorMessage = "Total hours are required")]
        [Range(1, 1000, ErrorMessage = "Total hours must be at least 1")]
        public int TotalHours { get; set; }

        [Range(0, 5, ErrorMessage = "Rate must be between 0 and 5")]
        public double Rate { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Certification { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Instructor is required")]
        public int InstructorId { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Contents are required")]
        public string ContentsJson { get; set; }    
    }
}
