using App.Application.Interfaces;
using App.Domain;
using App.Domain.Entities;

namespace App.Application.Services;

public class CountryService
{
    private readonly IUnitOfWork _uow;

    public CountryService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<Country>> GetAllCountriesAsync()
    {
        var countries = await _uow.Countries.GetAllAsync();
        return countries.OrderBy(c => c.Name);
    }

    public async Task<Country?> GetCountryByIdAsync(Guid id)
    {
        return await _uow.Countries.GetByIdAsync(id);
    }

    public async Task<Country?> GetCountryByCodeAsync(string code)
    {
        var countries = await _uow.Countries.FindAsync(c => c.Code == code);
        return countries.FirstOrDefault();
    }
}