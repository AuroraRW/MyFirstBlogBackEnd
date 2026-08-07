namespace MyFirstBlog.Dtos;

public record CreatePostResponseDto {
    public CreatePostItemDto Post { get; init; } = default!;
}

public record CreatePostItemDto {
    public string Title { get; init; } = default!;
    public string Description { get; init; } = default!;
    public string Slug { get; init; } = default!;
}
