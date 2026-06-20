using DevBoard.Domain.Enums;

namespace DevBoard.Application.DTOs
{
    public class UpdateTaskStatusDto
    {
        public ProjectTaskStatus NewStatus { get; set; }

    }
}
