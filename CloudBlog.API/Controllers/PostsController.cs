using CloudBlog.Core.Models;
using CloudBlog.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using static CloudBlog.API.DTOs.PostDtos;

namespace CloudBlog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly IPostRepository _repository;

        public PostsController(IPostRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Post>>> GetPosts()
        {
            var posts = await _repository.GetAllPosts();
            return Ok(posts);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Post>> GetPost(int id)
        {
            var post = await _repository.GetPostById(id);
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

            await _repository.CreatePost(post);
            return CreatedAtAction(nameof(GetPost), new { id = post.Id }, post);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePost(int id, CompletePostDto postDto)
        {
            var post = await _repository.GetPostById(id);
            if (post == null) return NotFound();
            else
            {
                post.Title = postDto.Title;
                post.Content = postDto.Content;
                post.UpdatedDate = DateTime.UtcNow;

                await _repository.UpdatePost(post);
                return Ok(post);
            }
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchPost(int id, PartialPostDto patchDto)
        {
            var post = await _repository.GetPostById(id);
            if (post == null) return NotFound();
            else
            {
                // Apply partial updates 
                if (patchDto.Title != null) post.Title = patchDto.Title;
                if (patchDto.Content != null) post.Content = patchDto.Content;
                post.UpdatedDate = DateTime.UtcNow;

                await _repository.UpdatePost(post);
                return Ok(post);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePost(int id)
        {
            var post = await _repository.GetPostById(id);
            if (post == null) return NotFound();
            else
            {
                await _repository.DeletePost(id);
                return NoContent();
            }
        }

        }

        {
        }
    }
}
