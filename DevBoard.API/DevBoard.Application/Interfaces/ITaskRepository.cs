using DevBoard.Domain.Entities;
namespace DevBoard.Application.Interfaces
{
    public interface ITaskRepository
    {
        Task<ProjectTask?> GetByIdAsync(Guid id);
        Task <List<ProjectTask>> GetAllProjectTasksAsync (Guid id);
        Task<List<ProjectTask>> GetAllProjectTasksByUserAsync(Guid userId);
        Task SaveAsync (ProjectTask task);
        Task DeleteAsync(Guid id);
    }
}
