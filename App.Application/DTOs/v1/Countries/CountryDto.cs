namespace App.Application.DTOs.v1.Countries;

public class CountryDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
}

public class CountryListDto
{
    public List<CountryDto> Countries { get; set; } = new();
}