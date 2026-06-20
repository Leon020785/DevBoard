using DevBoard.Domain.Entities;

namespace DevBoard.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync (Guid id);
        Task<User?> GetByEmailAsync (string email);
        Task<bool> ExistsAsync (string email);
        Task SaveAsync(User user);


    }
}
