using App.BLL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace App.BLL;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAppBllServices(this IServiceCollection services)
    {
        services.AddScoped<ServiceService>();
        services.AddScoped<BookingService>();
        services.AddScoped<MyServicesService>();
        services.AddScoped<ReviewService>();
        services.AddScoped<ProfileService>();
        services.AddScoped<CategoryService>();
        
        return services;
    }
}