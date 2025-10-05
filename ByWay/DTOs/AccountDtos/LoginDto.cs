using System.ComponentModel.DataAnnotations;

namespace ByWay.APIs.DTOs.AccountDtos
{
    public class LoginDto
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
