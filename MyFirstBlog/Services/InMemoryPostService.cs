using MyFirstBlog.Dtos;

namespace MyFirstBlog.Services
{
    public class InMemoryPostService : IPostService
    {
        private readonly List<PostDto> _posts = new();

        public IEnumerable<PostDto> GetPosts() => _posts;

        public PostDto? GetPost(string slug) => _posts.FirstOrDefault(p => p.Slug == slug);

        public PostDto CreatePost(string title, string body)
        {
            var slug = Slugify(title);
            var dto = new PostDto
            {
                Id = Guid.NewGuid(),
                Title = title,
                Slug = slug,
                Body = body ?? string.Empty,
                CreatedDate = DateTime.UtcNow
            };
            _posts.Add(dto);
            return dto;
        }

        private static string Slugify(string input) =>
            string.Join('-', (input ?? "").Trim().ToLowerInvariant()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }
}
