namespace MyFirstBlog.Dtos;

public record PostDto {
    public Guid Id { get; init; }
    public string Title { get; init; } = default!;
    public string Slug { get; init; } = default!;
    public string Body { get; init; } = default!;
    public DateTime CreatedDate { get; init; }
}
public class CreatePost
{
    public string title { get; set; }
    public string description { get; set; }
}

public class CreatePostResponse
{
    public CreatePost post { get; set; }
}
