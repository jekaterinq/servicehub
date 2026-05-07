using App.Application.DTOs.v1.Currencies;
using App.Domain;
using App.Domain.Entities;

namespace App.Application.Mappers
{
    public static class CurrencyMapper
    {
        public static CurrencyDto ToDto(Currency currency)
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