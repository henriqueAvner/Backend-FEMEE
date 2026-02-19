using System.ComponentModel.DataAnnotations;

namespace FEMEE_BACKEND.Controllers.DTOs
{
    public class UserUpdateDTO
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
