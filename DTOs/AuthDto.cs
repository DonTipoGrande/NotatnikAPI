using System.ComponentModel.DataAnnotations;

namespace NotesAPI.DTOs
{
    public class AuthDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
