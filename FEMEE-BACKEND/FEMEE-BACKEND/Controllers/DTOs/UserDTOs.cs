using System;

namespace FEMEE_BACKEND.Controllers.DTOs
{
    public class AuthLoginResponseDTO
    {
        public string? Token { get; set; }
        public UserDTO? User { get; set; }
    }

    public class UserDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? TipoUsuario { get; set; }
    }

    public class MessageDTO
    {
        public string? Message { get; set; }
    }
}
