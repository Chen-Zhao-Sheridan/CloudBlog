using System.ComponentModel.DataAnnotations;

namespace CloudBlog.API.DTOs
{
    public class PostDtos
    {
        public class CompletePostDto
        {
            [Required]
            [MaxLength(200)]
            public string Title { get; set; } = string.Empty;

            [Required]
            public string Content { get; set; } = string.Empty;
        }

        public class PartialPostDto
        {
            [MaxLength(200)]
            public string? Title { get; set; }

            public string? Content { get; set; }
        }
    }
}
