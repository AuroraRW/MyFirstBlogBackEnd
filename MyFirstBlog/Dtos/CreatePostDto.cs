using System.ComponentModel.DataAnnotations;

namespace MyFirstBlog.Dtos
{
    public class CreatePostDto
    {
        public string Title { get; init; } = default!;
        public string Description { get; init; } = default!;
    }
}
