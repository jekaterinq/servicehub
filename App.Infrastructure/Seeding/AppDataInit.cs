using App.Domain;
using App.Domain.Entities;
using App.Domain.Identity;
using App.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace App.Infrastructure.Seeding;

public static class AppDataInit
{
    public static void SeedAppData(AppDbContext context)
    {
        if (!context.ReportReasons.Any())
        {
            var reasons = new List<ReportReason>();

            var r1 = new ReportReason
            {
                Name = new LangStr("Inappropriate content", "en"),
                Description = new LangStr("Content that is offensive, explicit or violates platform rules", "en")
            };
            r1.Name.SetTranslation("Неприемлемый контент", "ru");
            r1.Name.SetTranslation("Sobimatu sisu", "et");
            r1.Description.SetTranslation("Контент, который является оскорбительным, откровенным или нарушает правила платформы", "ru");
            r1.Description.SetTranslation("Sisu, mis on solvav, sobimatu või rikub platvormi reegleid", "et");
            reasons.Add(r1);

            var r2 = new ReportReason
            {
                Name = new LangStr("Fraud or scam", "en"),
                Description = new LangStr("Suspicious activity or attempt to deceive users", "en")
            };
            r2.Name.SetTranslation("Мошенничество", "ru");
            r2.Name.SetTranslation("Pettus või kelmus", "et");
            r2.Description.SetTranslation("Подозрительная активность или попытка обмана пользователей", "ru");
            r2.Description.SetTranslation("Kahtlane tegevus või katse kasutajaid petta", "et");
            reasons.Add(r2);

            var r3 = new ReportReason
            {
                Name = new LangStr("Spam", "en"),
                Description = new LangStr("Unwanted or repetitive content", "en")
            };
            r3.Name.SetTranslation("Спам", "ru");
            r3.Name.SetTranslation("Rämpspost", "et");
            r3.Description.SetTranslation("Нежелательный или повторяющийся контент", "ru");
            r3.Description.SetTranslation("Soovimatu või korduv sisu", "et");
            reasons.Add(r3);

            var r4 = new ReportReason
            {
                Name = new LangStr("Incorrect service description", "en"),
                Description = new LangStr("Service description does not match the actual service", "en")
            };
            r4.Name.SetTranslation("Неверное описание услуги", "ru");
            r4.Name.SetTranslation("Vale teenuse kirjeldus", "et");
            r4.Description.SetTranslation("Описание услуги не соответствует реальности", "ru");
            r4.Description.SetTranslation("Teenuse kirjeldus ei vasta tegelikkusele", "et");
            reasons.Add(r4);

            var r5 = new ReportReason
            {
                Name = new LangStr("Offensive behavior", "en"),
                Description = new LangStr("Rude, abusive or inappropriate communication", "en")
            };
            r5.Name.SetTranslation("Оскорбительное поведение", "ru");
            r5.Name.SetTranslation("Solvav käitumine", "et");
            r5.Description.SetTranslation("Грубое, оскорбительное или неподобающее поведение", "ru");
            r5.Description.SetTranslation("Ebaviisakas või solvav suhtlus", "et");
            reasons.Add(r5);

            var r6 = new ReportReason
            {
                Name = new LangStr("Payment issue", "en"),
                Description = new LangStr("Issues related to payments or transactions", "en")
            };
            r6.Name.SetTranslation("Проблема с оплатой", "ru");
            r6.Name.SetTranslation("Makseprobleem", "et");
            r6.Description.SetTranslation("Проблемы, связанные с оплатой или транзакциями", "ru");
            r6.Description.SetTranslation("Makse või tehingutega seotud probleemid", "et");
            reasons.Add(r6);

            var r7 = new ReportReason
            {
                Name = new LangStr("Service not provided", "en"),
                Description = new LangStr("The service was not delivered as agreed", "en")
            };
            r7.Name.SetTranslation("Услуга не оказана", "ru");
            r7.Name.SetTranslation("Teenust ei osutatud", "et");
            r7.Description.SetTranslation("Услуга не была оказана как договорено", "ru");
            r7.Description.SetTranslation("Teenust ei osutatud kokkulepitud viisil", "et");
            reasons.Add(r7);

            var r8 = new ReportReason
            {
                Name = new LangStr("Other", "en"),
                Description = new LangStr("Other issues not listed above", "en")
            };
            r8.Name.SetTranslation("Другое", "ru");
            r8.Name.SetTranslation("Muu", "et");
            r8.Description.SetTranslation("Другие проблемы, не указанные выше", "ru");
            r8.Description.SetTranslation("Muud probleemid, mida pole loetletud", "et");
            reasons.Add(r8);

            context.ReportReasons.AddRange(reasons);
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
