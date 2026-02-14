using FEMEE_BACKEND.Models.Entities;
using FEMEE_BACKEND.Repository.Context;
using FEMEE_BACKEND.Repository.FEMEE.Infrastructure.Data.Repositories;
using FEMEE_BACKEND.Repository.Interfaces;

namespace FEMEE_BACKEND.Repository
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        private readonly FemeeContext _context;
        public UserRepository(FemeeContext context) : base(context)
        {
            _context = context;
        }

        public Task<bool> EmailExistsAsync(string email)
        {
            return Task.FromResult(_context.Users.Any(u => u.Email == email));
        }

        public Task<User?> GetByEmailAsync(string email)
        {
            return Task.FromResult(_context.Users.FirstOrDefault(u => u.Email == email));
        }
    }
}
