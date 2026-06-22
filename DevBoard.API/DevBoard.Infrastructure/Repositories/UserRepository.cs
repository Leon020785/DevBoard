using DevBoard.Application.Interfaces;
using DevBoard.Infrastructure.Persistence;
using DevBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevBoard.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DevBoardDbContext  _context;

    public UserRepository(DevBoardDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync (Guid id)
        {
            return(await _context.Users.FindAsync(id));
        }

        public async Task<User?> GetByEmailAsync (string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> ExistsAsync (string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public async Task SaveAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

        }
}
}
