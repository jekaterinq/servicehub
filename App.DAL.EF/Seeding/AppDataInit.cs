using App.Domain;
using App.Domain.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF.Seeding;

public static class AppDataInit
{
    public static void SeedAppData(AppDbContext context)
    {
        if (!context.Currencies.Any())
        {
            var currencies = new List<Currency>
            {
                new Currency { Code = "EUR", Symbol = "€" },
                new Currency { Code = "USD", Symbol = "$" },
                new Currency { Code = "GBP", Symbol = "£" }
            };

            context.Currencies.AddRange(currencies);
            context.SaveChanges();
        }
        
        if (!context.Countries.Any())
        {
            var countries = new List<Country>
            {
                new Country { Code = "EE", Name = "Estonia" },
                new Country { Code = "FI", Name = "Finland" },
                new Country { Code = "LV", Name = "Latvia" },
                new Country { Code = "LT", Name = "Lithuania" },
                new Country { Code = "DE", Name = "Germany" },
                new Country { Code = "PL", Name = "Poland" }
            };

            context.Countries.AddRange(countries);
            context.SaveChanges();
        }

        // Seed cities after countries
        if (!context.Cities.Any() && context.Countries.Any())
        {
            var estonia = context.Countries.First(c => c.Code == "EE");
            var germany = context.Countries.First(c => c.Code == "DE");
            var poland = context.Countries.First(c => c.Code == "PL");

            var cities = new List<City>
            {
                // Estonia
                new City { CountryId = estonia.Id, Name = "Tallinn" },
                new City { CountryId = estonia.Id, Name = "Tartu" },
                new City { CountryId = estonia.Id, Name = "Narva" },
                new City { CountryId = estonia.Id, Name = "Pärnu" },
                // Germany
                new City { CountryId = germany.Id, Name = "Berlin" },
                new City { CountryId = germany.Id, Name = "Munich" },
                new City { CountryId = germany.Id, Name = "Hamburg" },
                // Poland
                new City { CountryId = poland.Id, Name = "Warsaw" },
                new City { CountryId = poland.Id, Name = "Krakow" },
                new City { CountryId = poland.Id, Name = "Gdańsk" }
            };

            context.Cities.AddRange(cities);
            context.SaveChanges();
        }
    }


    public static void MigrateDatabase(AppDbContext context)
    {
        context.Database.Migrate();
    }

    public static void DeleteDatabase(AppDbContext context)
    {
        context.Database.EnsureDeleted();
    }

    public static void SeedIdentity(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
    {
        foreach (var (roleName, id) in InitialData.Roles)
        {
            var role = roleManager.FindByNameAsync(roleName).Result;

            if (role != null) continue;

            role = new AppRole()
            {
                Name = roleName,
            };

            var result = roleManager.CreateAsync(role).Result;
            if (!result.Succeeded)
            {
                throw new ApplicationException("Role creation failed!");
            }
        }


        foreach (var userInfo in InitialData.Users)
        {
            var user = userManager.FindByEmailAsync(userInfo.name).Result;
            if (user == null)
            {
                user = new AppUser()
                {
                    Email = userInfo.name,
                    UserName = userInfo.name,
                    EmailConfirmed = true
                };
                var result = userManager.CreateAsync(user, userInfo.password).Result;
                if (!result.Succeeded)
                {
                    throw new ApplicationException("User creation failed!");
                }
            }

            foreach (var role in userInfo.roles)
            {
                if (userManager.IsInRoleAsync(user, role).Result)
                {
                    Console.WriteLine($"User {user.UserName} already in role {role}");
                    continue;
                }

                var roleResult = userManager.AddToRoleAsync(user, role).Result;
                if (!roleResult.Succeeded)
                {
                    foreach (var error in roleResult.Errors)
                    {
                        Console.WriteLine(error.Description);
                    }
                }
                else
                {
                    Console.WriteLine($"User {user.UserName} added to role {role}");
                }
            }
        }
    }
}
