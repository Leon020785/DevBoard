using DevBoard.Domain.Enums;
namespace DevBoard.Application.DTOs
{
    public class CreateTaskDto
    {
        public string Title { get; set; } = string.Empty;
        public TaskPriority Priority {  get; set; }
        public DateTime? Deadline { get; set; }
    }
}
