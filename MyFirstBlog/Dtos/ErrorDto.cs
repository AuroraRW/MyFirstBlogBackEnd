using Microsoft.AspNetCore.Mvc;
namespace MyFirstBlog.Dtos;

public class ErrorResponse
{
    public List<string> errors { get; set; }
}
