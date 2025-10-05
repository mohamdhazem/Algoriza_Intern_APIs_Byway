using ByWay.APIs.DTOs.CourseDtos;

namespace ByWay.APIs.DTOs.CartDtos
{
    public class CartDto
    {
        public List<CourseCardDto> Courses { get; set; }

        public decimal Price { get; set; }

        public decimal Discount { get; set; } = 0;

        public decimal Tax { get; set; }

        public decimal Total { get; set; }
    }
}
