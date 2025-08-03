namespace MyFirstBlog.Dtos;

public record CreatePostDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = default!;
    public string Slug { get; init; } = default!;
    public string Description { get; init; } = default!;
    public DateTime CreatedDate { get; init; }
}
