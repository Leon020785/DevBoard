using DevBoard.Domain.Enums;
namespace DevBoard.Application.DTOs
{
    public class TaskResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public ProjectTaskStatus Status { get; set; }
        public TaskPriority Priority { get; set; }
        public string? AssigneeName { get; set; }
        public DateTime? Deadline { get; set; }
    }
}
