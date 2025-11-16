using CloudBlog.Core.Models;

namespace CloudBlog.Infrastructure
{
    public interface ICommentRepository
    {
        Task<IEnumerable<Comment>> GetAllComments();
        Task<Comment?> GetCommentById(int id);
        Task<IEnumerable<Comment>> GetCommentsByPostId(int postId);
        Task CreateComment(Comment comment);
        Task UpdateComment(Comment comment);
        Task DeleteComment(int id);
    }
}
