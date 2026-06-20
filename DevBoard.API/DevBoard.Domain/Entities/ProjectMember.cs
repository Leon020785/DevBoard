
using DevBoard.Domain.Enums;
namespace DevBoard.Domain.Entities
{
    public class ProjectMember
    {
        public Guid ProjectId { get; set; }
        public Guid UserId { get; set; } 
        public ProjectRole Role { get; set; }
        public DateTime JoinedAt { get; set; }
    }
}
