using System.ComponentModel.DataAnnotations;

namespace Application.Cqrs.Commands.Users.Register.Dtos
{
    public class RegisterReqDto
    {
        [Required]
        [MinLength(13)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;
    }
}
