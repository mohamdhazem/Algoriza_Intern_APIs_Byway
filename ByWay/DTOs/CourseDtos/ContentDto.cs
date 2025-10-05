using System.ComponentModel.DataAnnotations;

namespace ByWay.APIs.DTOs.CourseDtos
{
    public class ContentDto
    {
        [Required(ErrorMessage = "Content name is required")]
        [StringLength(200, ErrorMessage = "Name can't be longer than 200 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Lecture number is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Lecture number must be at least 1")]
        public int LecturesNumber { get; set; }

        [Required(ErrorMessage = "Content time is required")]
        public TimeSpan Time { get; set; }
    }
}
