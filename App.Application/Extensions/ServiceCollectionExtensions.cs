using App.Application.Interfaces;
using App.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace App.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        
        // Register Services
        services.AddScoped<ServiceService>();
        services.AddScoped<BookingService>();
        services.AddScoped<MyServicesService>();
        services.AddScoped<ReviewService>();
        services.AddScoped<ProfileService>();
        services.AddScoped<CategoryService>();
        services.AddScoped<TagService>();
        services.AddScoped<ReportService>();
        services.AddScoped<ReportReasonService>();
        services.AddScoped<CountryService>();
        services.AddScoped<CurrencyService>();
        
        return services;
    }
}