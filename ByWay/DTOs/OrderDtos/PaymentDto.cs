using System.ComponentModel.DataAnnotations;

namespace ByWay.APIs.DTOs.OrderDtos
{
    public class PaymentDto
    {
        [Required]
        [StringLength(100)]
        public string Country { get; set; }

        [Required]
        [StringLength(100)]
        public string State { get; set; }

        [Required]
        [StringLength(100)]
        public string CardName { get; set; }

        [Required]
        [RegularExpression(@"^\d{16}$", ErrorMessage = "Card number must be 16 digits.")]
        public string CardNumber { get; set; }

        [Required]
        [RegularExpression(@"^(0[1-9]|1[0-2])$", ErrorMessage = "Invalid expiry month.")]
        public string ExpiryMonth { get; set; }

        [Required]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "Invalid expiry year.")]
        public string ExpiryYear { get; set; }

        [Required]
        [RegularExpression(@"^\d{3,4}$", ErrorMessage = "Invalid CVV.")]
        public string CVV { get; set; }
    }
}
