using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.Application.DTOs.v1.Currencies;
using App.Application.Services;
using App.Application.Mappers;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.ApiControllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[AllowAnonymous]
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
        
         var currencyDtos = currencies.Select(CurrencyMapper.ToDto).Where(x => x != null).ToList()!;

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