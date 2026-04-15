using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.BLL.Services;
using App.DTO.v1.Currencies;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.ApiControllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class CurrenciesController : ControllerBase
{
    private readonly CurrencyService _currencyService;

    public CurrenciesController(CurrencyService currencyService)
    {
        _currencyService = currencyService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(CurrencyListDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CurrencyListDto>> GetCurrencies()
    {
        var currencies = await _currencyService.GetAllCurrenciesAsync();
        
        var currencyDtos = currencies.Select(c => new CurrencyDto
        {
            Id = c.Id,
            Code = c.Code,
            Symbol = c.Symbol
        }).ToList();

        return Ok(new CurrencyListDto
        {
            Currencies = currencyDtos
        });
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CurrencyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CurrencyDto>> GetCurrency(Guid id)
    {
        var currency = await _currencyService.GetCurrencyByIdAsync(id);
        if (currency == null)
            return NotFound();

        return Ok(new CurrencyDto
        {
            Id = currency.Id,
            Code = currency.Code,
            Symbol = currency.Symbol
        });
    }
}