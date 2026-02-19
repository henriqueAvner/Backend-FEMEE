using System.ComponentModel.DataAnnotations;

namespace FEMEE_BACKEND.Controllers.DTOs
{
    public class LoginRequestDTO
    {
        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string? Password { get; set; }
    }

    public class RegisterRequestDTO
    {
        [Required]
        public string? Name { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }  
        [Required]
        [MinLength(6)]
        public string? Password { get; set; }

        [Required]
        public string? TipoUsuario { get; set; }
    }
}
