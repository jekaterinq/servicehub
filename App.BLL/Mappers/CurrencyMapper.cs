using App.Domain;
using App.DTO.v1.Currencies;

namespace App.BLL.Mappers
{
    public static class CurrencyMapper
    {
        public static CurrencyDto ToDto(App.Domain.Currency currency)
        {
            return new CurrencyDto
            {
                Id = currency.Id,
                Code = currency.Code,
                Symbol = currency.Symbol
            };
        }
    }
}