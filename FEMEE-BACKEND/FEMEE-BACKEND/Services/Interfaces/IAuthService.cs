using FEMEE_BACKEND.Models.Entities;
using System.Threading.Tasks;

namespace FEMEE_BACKEND.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string?> AuthenticateAsync(string email, string password);
        Task<User> RegisterAsync(User user, string password);
    }
}
