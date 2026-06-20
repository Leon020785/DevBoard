using DevBoard.Application.DTOs;
using DevBoard.Domain.Enums;

namespace DevBoard.Application.Interfaces
{
    public interface ITaskService
    {
        Task<TaskResponseDto> CreateAsync(CreateTaskDto dto);
        Task<List<TaskResponseDto>> GetAllForUserAsync(Guid userId);
        Task<List<TaskResponseDto>> GetByProjectAsync(Guid projectId);
        Task UpdateStatusAsync (Guid taskId, UpdateTaskStatusDto dto);
        Task AssignAsync(Guid taskId, Guid userId);
        Task DeleteAsync(Guid id);

    }
}
