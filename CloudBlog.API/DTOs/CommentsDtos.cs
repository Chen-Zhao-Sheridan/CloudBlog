using System.ComponentModel.DataAnnotations;

namespace CloudBlog.API.DTOs
{
    public class CommentsDtos
    {
        public class CompleteCommentDto
        {
            [Required]
            [MaxLength(100)]
            public string Name { get; set; } = string.Empty;

            [Required]
            [MaxLength(150)]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            [MaxLength(1000)]
            public string Content { get; set; } = string.Empty;
        }

        public class PartialCommentDto
        {
            [MaxLength(100)]
            public string? Name { get; set; }

            [MaxLength(150)]
            [EmailAddress]
            public string? Email { get; set; }

            [MaxLength(1000)]
            public string? Content { get; set; }
        }
    }
}
