namespace ETicaret.Business.Dtos;

public class CategorySaveDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
}