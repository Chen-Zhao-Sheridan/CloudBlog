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
            return null;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Post>> GetPost(int id)
        {
            return null;
        }

        [HttpPost]
        public async Task<ActionResult<Post>> CreatePost(CompletePostDto postDto)
        {
            return null;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePost(int id, CompletePostDto postDto)
        {
            return null;
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> PatchPost(int id, PartialPostDto patchDto)
        {
            return null;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePost(int id)
        {
            return null;
        }

        }

        {
        }
    }
}
