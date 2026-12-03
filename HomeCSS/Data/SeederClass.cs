
namespace HomeCSS.Data;

public static class SeederClass
{
    public static async Task Seed(this IApplicationBuilder app, string env = "Production")
    {
        var srvcProv = app.ApplicationServices.CreateScope().ServiceProvider;

        if (env == "Production")
        {
            await SeedUsersAndRoles(srvcProv);
        }
        else
        {
            await SeedUsersAndRoles(srvcProv);
            await SeedData(srvcProv);
        }
    }

    private static async Task SeedUsersAndRoles(IServiceProvider srvc)
    {
        var userMngr = srvc.GetRequiredService<UserManager<AppUser>>();
        var roleMngr = srvc.GetRequiredService<RoleManager<IdentityRole>>();

        IdentityResult? result = null;

        var adminUser = new AppUser
        {
            UserName = "Admin",
            Name = "Super User",
            Address = "Sinunuc, Zamboanga City, Zamboanga Del Sur",
        };

        string superUserRole = "Admin";
        string[] roles = ["User", superUserRole];

        foreach (var role in roles)
        {
            if (await roleMngr.FindByNameAsync(role) == null)
            {
                result = await roleMngr.CreateAsync(new IdentityRole { Name = role });
            }
        }

        if (result?.Succeeded == true)
        {
            result = await userMngr.CreateAsync(adminUser, "Admin123&&&");
        }

        if (result?.Succeeded == true)
        {
            _ = await userMngr.AddToRoleAsync(adminUser, superUserRole);
        }
    }

    private static async Task SeedData(IServiceProvider srvc)
    {
        var userMngr = srvc.GetRequiredService<UserManager<AppUser>>();
        var ctx = srvc.GetRequiredService<AppDbContext>();

        HomeCareServiceModel[] hcsms = [
            new HomeCareServiceModel {
                Name = "Massage",
                Description = "We push your body to its fully well.",
                Image = "/img/massage.jpg"
            },
            new HomeCareServiceModel {
                Name = "Manicure",
                Description = "We clean your nails savagely.",
                Image = "/img/Manicure.jpg"
            },
            new HomeCareServiceModel {
                Name = "Laundry",
                Description = "Busy? Can't wash your clothes? No worries. We cover that for you!",
                Image = "/img/laundry.jpg"
            },
            new HomeCareServiceModel {
                Name = "Goldsmith",
                Description = "Throught gold, you can show them how treasure they are to you.",
                Image = "/img/goldsmith.jpg"
            },
            new HomeCareServiceModel {
                Name = "Cook",
                Description = "In your special event, we make you special dishes.",
                Image = "/img/cook.jpg"
            },
            new HomeCareServiceModel {
                Name = "Baby sitter",
                Description = "We will take care of your baby carefully.",
                Image = "/img/babySitter.jpg"
            },
        ];

        if (!ctx.HomeCareServices.Any())
        {
            await ctx.HomeCareServices.AddRangeAsync(hcsms);

            await ctx.SaveChangesAsync();
        }

        var user = new AppUser
        {
            UserName = "TotuLotu",
            Name = "Totu Lotu",
            Address = "Mallow-mallow, Jolo, Sulu",
            Image = "/img/totulotu.png",
            PhoneNumber = "09090909091",
            Email = "tolo@gmail.com",
            DOB = new DateTime(2000, 11, 7)
        };

        Applicant[] apls = [
            new Applicant
            {
                HomeCareServiceModelId = ctx.HomeCareServices.First(x => x.Name == "Laundry").Id,
                IsNotAvailable = false,
                IsPerson = true,
                Price = 200,
                AppUser = user,
            }
        ];

        if (!ctx.Applicants.Any())
        {
            var result = await userMngr.CreateAsync(user, "TotuLotu000&&&");

            if (result.Succeeded)
            {
                result = await userMngr.AddToRoleAsync(user!, "User");
            }

            if (result.Succeeded)
            {
                user = await userMngr.FindByNameAsync("TotuLotu");

                apls[0].AppUserId = user!.Id;
                await ctx.Applicants.AddRangeAsync(apls);

                await ctx.SaveChangesAsync();
            }
        }
    }
}
