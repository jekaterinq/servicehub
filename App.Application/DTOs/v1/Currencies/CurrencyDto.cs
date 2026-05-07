namespace App.Application.DTOs.v1.Currencies;

public class CurrencyDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = default!;
    public string Symbol { get; set; } = default!;
}

public class CurrencyListDto
{
    public List<CurrencyDto> Currencies { get; set; } = new();
}