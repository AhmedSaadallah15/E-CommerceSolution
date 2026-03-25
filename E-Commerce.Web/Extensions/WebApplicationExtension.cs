using E_Commerce.Domain.Contracts;
using E_Commerce.Persistence.Data.DbContexts;
using E_Commerce.Persistence.IdentityData.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace E_Commerce.Web.Extensions;

public static class WebApplicationExtension
{

   public static async Task<WebApplication> MigrateDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
        var penndingMigrate = await dbContext.Database.GetAppliedMigrationsAsync();
        if (penndingMigrate.Any())
        {
          await dbContext.Database.MigrateAsync();
        }

        return app;
    }

    public static async Task<WebApplication> MigrateIdentityDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<StoreIdentityDbContext>();
        var penndingMigrate = await dbContext.Database.GetAppliedMigrationsAsync();
        if (penndingMigrate.Any())
        {
            await dbContext.Database.MigrateAsync();
        }

        return app;
    }


    public static async Task<WebApplication> SeedDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var DataInitializer = scope.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Default");
      await  DataInitializer.InitializeAsync();

        return app;
    }

    public static async Task<WebApplication> SeedIdentityDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var DataInitializer = scope.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Identity");
        await DataInitializer.InitializeAsync();

        return app;
    }

}
