using App.Application.Interfaces;
using App.Domain;
using App.Domain.Entities;

namespace App.Application.Services;

public class CurrencyService
{
    private readonly IUnitOfWork _uow;

    public CurrencyService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IEnumerable<Currency>> GetAllCurrenciesAsync()
    {
        var currencies = await _uow.Currencies.GetAllAsync();
        return currencies.OrderBy(c => c.Code);
    }

    public async Task<Currency?> GetCurrencyByIdAsync(Guid id)
    {
        return await _uow.Currencies.GetByIdAsync(id);
    }

    public async Task<Currency?> GetCurrencyByCodeAsync(string code)
    {
        var currencies = await _uow.Currencies.FindAsync(c => c.Code == code);
        return currencies.FirstOrDefault();
    }
}