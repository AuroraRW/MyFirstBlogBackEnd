namespace MyFirstBlog.Dtos;

//CreatePostDto serves to standardize input from body for the purpose of creating post
//objects in the backend database.

public record CreatePostDto {
    public string Title { get; init; } = default!;
    public string Description { get; init; } = default!;
}