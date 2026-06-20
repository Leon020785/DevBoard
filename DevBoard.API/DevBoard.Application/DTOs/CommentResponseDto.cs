namespace DevBoard.Application.DTOs
{
    public class CommentResponseDto
    {
       public Guid Id { get; set; }
       public string Body { get; set; } = string.Empty;
       public string AuthorName { get; set; } = string.Empty;
       public DateTime CreatedAt { get; set; }
    }
}
