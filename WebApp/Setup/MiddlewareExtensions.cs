using System;
using System.Threading.Tasks;
using Asp.Versioning.ApiExplorer;
using App.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace WebApp.Setup;

// Middleware to set LangStr.CurrentCultureProvider from current request culture
public class LangStrCultureMiddleware
{
    private readonly RequestDelegate _next;

    public LangStrCultureMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Set the culture provider to get current request's UI culture
        LangStr.CurrentCultureProvider = () =>
        {
            try
            {
                // First try: get from IRequestCultureFeature (set by localization middleware)
                var requestCultureFeature = context.RequestServices.GetService<IRequestCultureFeature>();
                var culture = requestCultureFeature?.RequestCulture?.UICulture?.Name;
                
                System.Diagnostics.Debug.WriteLine($"[LangStrCultureMiddleware] IRequestCultureFeature culture: {culture}");
                
                if (string.IsNullOrWhiteSpace(culture))
                {
                    // Fallback: try to get from cookie directly
                    var cookie = context.Request.Cookies[CookieRequestCultureProvider.DefaultCookieName];
                    System.Diagnostics.Debug.WriteLine($"[LangStrCultureMiddleware] Cookie value: {cookie}");
                    
                    if (!string.IsNullOrEmpty(cookie))
                    {
                        // Cookie format: "c=en|uic=en" or "c=en-EE|uic=en-EE"
                        var parts = cookie.Split('|');
                        foreach (var part in parts)
                        {
                            if (part.StartsWith("uic="))
                            {
                                culture = part.Substring(4);
                                break;
                            }
                            else if (part.StartsWith("c=") && culture == null)
                            {
                                culture = part.Substring(2);
                            }
                        }
                    }
                }
                
                return culture;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LangStrCultureMiddleware] Error: {ex.Message}");
                return null;
            }
        };

        await _next(context);
    }
}

public static class MiddlewareExtensions
{
    public static WebApplication UseAppMiddleware(this WebApplication app)
    {
        app.UseForwardedHeaders();

        app.UseRequestLocalization(
            options: app.Services.GetService<IOptions<RequestLocalizationOptions>>()?.Value!);

        // Use our custom middleware to set LangStr.CurrentCultureProvider
        app.UseMiddleware<LangStrCultureMiddleware>();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseMigrationsEndPoint();
        }
        else
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }

    public static WebApplication UseAppSwagger(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Service Manager API v1");
        });

        return app;
    }

    public static WebApplication MapAppEndpoints(this WebApplication app)
    {
        app.MapStaticAssets();

        // Map API controllers (v1)
        app.MapControllers();

        app.MapControllerRoute(
                name: "area",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.MapRazorPages()
            .WithStaticAssets();

        return app;
    }
}