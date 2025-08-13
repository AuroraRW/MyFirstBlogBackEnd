using System.Text.Json.Serialization;

namespace MyFirstBlog.Dtos;

public record PostDto {
    public Guid Id { get; init; }
    public string Title { get; init; } = default!;
    public string Slug { get; init; } = default!;
    [JsonPropertyName("description")]
    public string Body { get; init; } = default!;
    public DateTime CreatedDate { get; init; }
}
