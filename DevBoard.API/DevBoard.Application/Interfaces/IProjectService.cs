using DevBoard.Application.DTOs;
namespace DevBoard.Application.Interfaces
{
    public interface IProjectService
    {
        Task<ProjectResponseDto> CreateAsync(CreateProjectDto dto);
        Task<ProjectResponseDto> GetByIdAsync(Guid id);
        Task<ProjectResponseDto> AddMemberAsync(Guid projectId, Guid userId);
        Task<ProjectResponseDto> DeleteAsync(Guid id);
        Task<List<ProjectResponseDto>> GetAllForUserAsync(Guid userId);
    }
}
