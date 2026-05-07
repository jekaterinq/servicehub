using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.Application.DTOs.v1.Countries;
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
public class CountriesController : ControllerBase
{
    private readonly CountryService _countryService;

    public CountriesController(CountryService countryService)
    {
        _countryService = countryService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(CountryListDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CountryListDto>> GetCountries()
    {
        var countries = await _countryService.GetAllCountriesAsync();
        
         var countryDtos = countries.Select(CountryMapper.ToDto).Where(x => x != null).ToList()!;

        return Ok(new CountryListDto
        {
            Countries = countryDtos
        });
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CountryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CountryDto>> GetCountry(Guid id)
    {
        var country = await _countryService.GetCountryByIdAsync(id);
        if (country == null)
            return NotFound();

        return Ok(new CountryDto
        {
            Id = country.Id,
            Code = country.Code,
            Name = country.Name
        });
    }
}