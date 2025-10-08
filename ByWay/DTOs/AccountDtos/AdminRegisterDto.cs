using System.ComponentModel.DataAnnotations;

namespace ByWay.APIs.DTOs.AccountDtos
{
    public class AdminRegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
