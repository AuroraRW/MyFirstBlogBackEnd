namespace MyFirstBlog.Entities;
public record Post {
    public Guid Id { get; init; }
    public string Title { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public string Body { get; init; } = default!;
    public DateTime CreatedDate { get; init; }
}
