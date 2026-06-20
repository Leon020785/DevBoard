using DevBoard.Application.DTOs;

namespace DevBoard.Application.Interfaces
{
    public interface ICommentService
    {
        Task <CommentResponseDto> AddCommentAsync(Guid TaskId,Guid userId, string body);
        Task DeleteAsync (Guid commentId);

    }
}