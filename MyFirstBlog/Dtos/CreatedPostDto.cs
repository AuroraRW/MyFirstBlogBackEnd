namespace MyFirstBlog.Dtos;

public record CreatedPostDto {
    public string Title { get; init; } = default!;
    public string Description { get; init; } = default!;
    public string Slug { get; init; } = default!;
}
