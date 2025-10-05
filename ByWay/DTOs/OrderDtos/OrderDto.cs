using System.ComponentModel.DataAnnotations;

namespace ByWay.APIs.DTOs.OrderDtos
{
    public class OrderDto
    {
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Total price must be a positive value.")]
        public decimal TotalPrice { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Tax must be a positive value.")]
        public decimal Tax { get; set; }

        [Required]
        public PaymentDto Payment { get; set; }
    }
}
