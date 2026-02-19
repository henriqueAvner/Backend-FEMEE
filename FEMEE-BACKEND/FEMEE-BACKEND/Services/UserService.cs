using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Interfaces;
using FEMEE_BACKEND.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FEMEE_BACKEND.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> CreateUserAsync(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Nome))
                throw new System.ArgumentException("Nome é obrigatório");
            if (string.IsNullOrWhiteSpace(user.Email))
                throw new System.ArgumentException("Email é obrigatório");
            if (string.IsNullOrWhiteSpace(user.Senha))
                throw new System.ArgumentException("Senha é obrigatória");
            if (user?.TipoUsuario == null)
                throw new System.ArgumentException("Tipo de usuário é obrigatório");

            if (await _userRepository.EmailExistsAsync(user.Email!))
                throw new System.InvalidOperationException("Email já cadastrado");

            var allUsers = await _userRepository.GetAllAsync();
            if (allUsers.Any(u => u.Nome == user.Nome))
                throw new System.InvalidOperationException("Nome de usuário já cadastrado");

            await _userRepository.AddAsync(user);
            return user;
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<User> UpdateUserAsync(User user)
        {
            var existing = await _userRepository.GetByIdAsync(user.Id);
            if (existing == null)
                throw new System.Exception("Usuário não encontrado.");

            // Não permitir update para email já existente
            var allUsers = await _userRepository.GetAllAsync();
            if (allUsers.Any(u => u.Id != user.Id && u.Email == user.Email))
                throw new System.InvalidOperationException("Já existe outro usuário com este email.");

            existing.Nome = user.Nome;
            existing.Email = user.Email;
            existing.TipoUsuario = user.TipoUsuario;
            // Não atualizar senha aqui por segurança (deve ser endpoint próprio)
            await _userRepository.UpdateAsync(existing);
            return existing;
        }

        public async Task DeleteUserAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new System.Exception("Usuário não encontrado.");
            // Aqui poderia validar se o usuário está vinculado a time/jogador/campeonato antes de excluir
            await _userRepository.DeleteAsync(id);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _userRepository.GetByEmailAsync(email);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _userRepository.EmailExistsAsync(email);
        }
    }
}
