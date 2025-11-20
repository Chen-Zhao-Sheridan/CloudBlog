using CloudBlog.Core.Models;
using CloudBlog.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static CloudBlog.API.DTOs.CommentsDtos;

namespace CloudBlog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentRepository _repository;

        public CommentsController(ICommentRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Comment>>> GetAllComments()
        {
            var comments = await _repository.GetAllComments();
            return Ok(comments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Comment>> GetComment(int id)
        {
            var comment = await _repository.GetCommentById(id);
            if (comment == null) return NotFound();
            else return Ok(comment);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateComment(int id, CompleteCommentDto commentDto)
        {
            var comment = await _repository.GetCommentById(id);
            if (comment == null) return NotFound();
            else
            {
                comment.Name = commentDto.Name;
                comment.Email = commentDto.Email;
                comment.Content = commentDto.Content;

                await _repository.UpdateComment(comment);
                return Ok(comment);
            }
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchComment(int id, PartialCommentDto patchDto)
        {
            var comment = await _repository.GetCommentById(id);
            if (comment == null) return NotFound();
            else
            {
                if (patchDto.Name != null) comment.Name = patchDto.Name;
                if (patchDto.Email != null) comment.Email = patchDto.Email;
                if (patchDto.Content != null) comment.Content = patchDto.Content;

                await _repository.UpdateComment(comment);
                return Ok(comment);
            }

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var comment = await _repository.GetCommentById(id);
            if (comment == null) return NotFound();
            else
            {
                await _repository.DeleteComment(id);
                return NoContent();
            }
        }
    }
}
