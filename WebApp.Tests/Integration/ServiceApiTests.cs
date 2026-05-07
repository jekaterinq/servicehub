using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using App.Infrastructure.Persistence;
using App.Domain;
using App.Domain.Entities;
using App.Domain.Identity;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using WebApp.Tests.Helpers;
using Xunit;
using Xunit.Abstractions;

namespace WebApp.Tests.Integration;

public class ServiceApiTests : IClassFixture<TestApplicationFactory>
{
    private readonly ITestOutputHelper _testOutputHelper;
    private readonly HttpClient _client;
    private readonly IServiceScopeFactory _scopeFactory;

    public ServiceApiTests(TestApplicationFactory factory, ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
        _client = factory.CreateClient();
        _scopeFactory = factory.Services.GetRequiredService<IServiceScopeFactory>();
    }

    private void SetUser(Guid userId)
    {
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Test", userId.ToString());
    }

    private async Task SeedMinimalData(Guid userId)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var user = new AppUser
        {
            Id = userId,
            UserName = "test@test.com",
            Email = "test@test.com"
        };

        var profile = new Profile
        {
            Id = Guid.NewGuid(),
            AppUserId = userId,
            FirstName = "Test",
            LastName = "User"
        };

        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = new LangStr("Cat", "en"),
            Description = new LangStr("Desc", "en"),
            Slug = "cat",
            IsActive = true
        };

        var currency = new Currency
        {
            Id = Guid.NewGuid(),
            Code = "EUR",
            Symbol = "€"
        };

        var country = new Country
        {
            Id = Guid.NewGuid(),
            Name = new LangStr("Estonia", "en"),
            Code = "EE"
        };

        db.Users.Add(user);
        db.Profiles.Add(profile);
        db.Categories.Add(category);
        db.Currencies.Add(currency);
        db.Countries.Add(country);

        await db.SaveChangesAsync();
    }
    
    [Fact]
    public async Task CreateService_ShouldReturn201()
    {
        var userId = Guid.NewGuid();

        await SeedMinimalData(userId);
        SetUser(userId);

        var dto = new
        {
            Title = "Test Service",
            Description = "Test description",
            Price = 100,
            DurationMinutes = 60
        };

        var response = await _client.PostAsync(
            "/api/v1/services",
            new StringContent(
                JsonSerializer.Serialize(dto),
                Encoding.UTF8,
                "application/json")
        );

        var body = await response.Content.ReadAsStringAsync();
        _testOutputHelper.WriteLine(body);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task DeleteService_ShouldReturn204_WhenOwner()
    {
        var userId = Guid.NewGuid();
        await SeedMinimalData(userId);

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var category = db.Categories.First();
        var currency = db.Currencies.First();
        var country = db.Countries.First();

        var service = new Service
        {
            Id = Guid.NewGuid(),
            ProviderId = userId,
            Title = "Test",
            Description = "Test",
            Price = 100,
            DurationMinutes = 60,
            CategoryId = category.Id,
            CurrencyId = currency.Id,
            CountryId = country.Id
        };

        db.Services.Add(service);
        await db.SaveChangesAsync();

        SetUser(userId);

        var response = await _client.DeleteAsync($"/api/v1/services/{service.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }
    
    [Fact]
    public async Task DeleteService_ShouldReturn404_WhenNotOwner()
    {
        var ownerId = Guid.NewGuid();
        var otherUser = Guid.NewGuid();

        await SeedMinimalData(ownerId);

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var category = db.Categories.First();
        var currency = db.Currencies.First();
        var country = db.Countries.First();

        var service = new Service
        {
            Id = Guid.NewGuid(),
            ProviderId = ownerId,
            Title = "Test",
            Description = "Test",
            Price = 100,
            DurationMinutes = 60,
            CategoryId = category.Id,
            CurrencyId = currency.Id,
            CountryId = country.Id
        };

        db.Services.Add(service);
        await db.SaveChangesAsync();

        SetUser(otherUser);

        var response = await _client.DeleteAsync($"/api/v1/services/{service.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task CreateService_ShouldReturn401_WhenUnauthorized()
    {
        var dto = new
        {
            Title = "Unauthorized Service",
            Description = "Test",
            Price = 100,
            DurationMinutes = 60
        };

        var response = await _client.PostAsync(
            "/api/v1/services",
            new StringContent(
                JsonSerializer.Serialize(dto),
                Encoding.UTF8,
                "application/json")
        );

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
    
    [Fact]
    public async Task GetService_ShouldReturn404_WhenNotFound()
    {
        var userId = Guid.NewGuid();

        await SeedMinimalData(userId);
        SetUser(userId);

        var response = await _client.GetAsync(
            $"/api/v1/services/{Guid.NewGuid()}"
        );

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}