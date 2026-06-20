using DevBoard.Domain.Enums;


namespace DevBoard.Domain.Entities
{
    public class Tag
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public List<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    }
}
