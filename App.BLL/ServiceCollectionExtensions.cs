using App.BLL.Services;
using App.DAL.EF;
using Contracts.DAL;
using Contracts.DAL.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace App.BLL;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAppBllServices(this IServiceCollection services)
    {
        // Register Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        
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