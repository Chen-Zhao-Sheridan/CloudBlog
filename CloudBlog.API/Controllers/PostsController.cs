using CloudBlog.Core.Models;
using CloudBlog.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static CloudBlog.API.DTOs.CommentsDtos;
using static CloudBlog.API.DTOs.PostDtos;

namespace CloudBlog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly IPostRepository _postRepository;
        private readonly ICommentRepository _commentRepository;

        public PostsController(IPostRepository repository, ICommentRepository commentRepository)
        {
            _postRepository = repository;
            _commentRepository = commentRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Post>>> GetPosts()
        {
            var posts = await _postRepository.GetAllPosts();
            return Ok(posts);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Post>> GetPost(int id)
        {
            var post = await _postRepository.GetPostById(id);
            if (post == null) return NotFound();
            else return Ok(post);
        }

        [HttpPost]
        public async Task<ActionResult<Post>> CreatePost(CompletePostDto postDto)
        {
            var post = new Post
            {
                Title = postDto.Title,
                Content = postDto.Content
            };

            await _postRepository.CreatePost(post);
            return CreatedAtAction("GetPost", new { id = post.Id }, post);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePost(int id, CompletePostDto postDto)
        {
            var post = await _postRepository.GetPostById(id);
            if (post == null) return NotFound();
            else
            {
                post.Title = postDto.Title;
                post.Content = postDto.Content;
                post.UpdatedDate = DateTime.UtcNow;

                await _postRepository.UpdatePost(post);
                return Ok(post);
            }
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchPost(int id, PartialPostDto patchDto)
        {
            var post = await _postRepository.GetPostById(id);
            if (post == null) return NotFound();
            else
            {
                // Apply partial updates 
                if (patchDto.Title != null) post.Title = patchDto.Title;
                if (patchDto.Content != null) post.Content = patchDto.Content;
                post.UpdatedDate = DateTime.UtcNow;

                await _postRepository.UpdatePost(post);
                return Ok(post);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePost(int id)
        {
            var post = await _postRepository.GetPostById(id);
            if (post == null) return NotFound();
            else
            {
                await _postRepository.DeletePost(id);
                return NoContent();
            }
        }

        [HttpGet("{postId}/comments")]
        public async Task<ActionResult<IEnumerable<Comment>>> GetCommentsForPost(int postId)
        {
            var post = await _postRepository.GetPostById(postId);
            if (post == null) return NotFound("Post not found");
            else
            {
                var comments = await _commentRepository.GetCommentsByPostId(postId);
                return Ok(comments);
            }
        }

        [HttpPost("{postId}/comments")]
        public async Task<ActionResult<Comment>> CreateCommentForPost(int postId, CompleteCommentDto commentDto)
        {
            var post = await _postRepository.GetPostById(postId);
            if (post == null) return NotFound("Post not found");
            else
            {
                var comment = new Comment
                {
                    PostId = postId,
                    Name = commentDto.Name,
                    Email = commentDto.Email,
                    Content = commentDto.Content,
                    Post = post // not too sure if this is correct as this is marked as a nav property? idk
                };

                await _commentRepository.CreateComment(comment);
                // Even though we are in the posts controller, we should use the comment controller name
                // because we are making a comment here
                return CreatedAtAction("GetComment", "Comments", new { id = comment.Id }, comment);
            }

        }
    }
}
