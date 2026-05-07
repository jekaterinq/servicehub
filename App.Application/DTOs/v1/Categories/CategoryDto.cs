namespace App.Application.DTOs.v1.Categories;

public class CategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public bool IsActive { get; set; }
    public int ServicesCount { get; set; }
}

public class CategoryListDto
{
    public List<CategoryDto> Categories { get; set; } = new();
}