using DevBoard.Domain.Entities;

namespace DevBoard.Application.Interfaces
{
    public interface IProjectRepository
    {
        Task<Project?> GetProjectByIdAsync(Guid id);
        Task <List<Project>> GetAllProjectsByUserIdAsync(Guid userId);
        Task SaveAsync (Project project);
        Task DeleteAsync (Guid Id);
        
    }
}
