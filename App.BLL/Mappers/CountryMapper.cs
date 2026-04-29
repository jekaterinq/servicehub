using App.Domain;
using App.DTO.v1.Countries;

namespace App.BLL.Mappers
{
    public static class CountryMapper
    {
        public static CountryDto ToDto(App.Domain.Country country)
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