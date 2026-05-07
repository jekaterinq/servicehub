using App.Application.DTOs.v1.Countries;
using App.Domain;
using App.Domain.Entities;

namespace App.Application.Mappers
{
    public static class CountryMapper
    {
        public static CountryDto ToDto(Country country)
        {
            
            return new CountryDto
            {
                Id = country.Id,
                Code = country.Code,
                Name = country.Name
            };
        }
    }
}