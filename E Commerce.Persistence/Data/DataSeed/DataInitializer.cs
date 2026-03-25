using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Data.DataSeed;

public class DataInitializer : IDataInitializer
{
    private readonly StoreDbContext _dbContext;

    public DataInitializer(StoreDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task InitializeAsync()
    {
        try
        {
            var hasProducts = await _dbContext.Products.AnyAsync();
            var hasBrands = await _dbContext.ProductBrands.AnyAsync();
            var hasTypes = await _dbContext.ProductTypes.AnyAsync();
            var hasDeliveryMethod = await _dbContext.Set<DeliveryMethod>().AnyAsync();

            if (hasProducts && hasBrands && hasTypes && hasDeliveryMethod) return;

            if (!hasBrands)
            {
              await  SeedData<ProductBrand , int>("brands.json" , _dbContext.ProductBrands);
            }
            if (!hasTypes)
            {
                await SeedData<ProductType, int>("types.json", _dbContext.ProductTypes);
            }
            await _dbContext.SaveChangesAsync();
            if (!hasProducts)
            {
                await SeedData<Product, int>("products.json", _dbContext.Products);
            }
           

            if (!hasDeliveryMethod)
            {
                await SeedData<DeliveryMethod, int>("delivery.json", _dbContext.Set<DeliveryMethod>());
            }

            await _dbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {

            Console.WriteLine($"Data Seeding Failed {ex}");
        }

    }


    private async Task SeedData<T , TKey>(string fileName , DbSet<T> dbSet)where T : BaseEntity<TKey>
    {

        var filePath = @"..\E Commerce.Persistence\Data\DataSeed\JSONFiles\"+ fileName;

        if (!File.Exists(filePath)) throw new FileNotFoundException($"File {fileName} Is Not Exists");

        try
        {
           using var dataStream = File.OpenRead(filePath);
            var data = await JsonSerializer.DeserializeAsync<List<T>>(dataStream , new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            });

            if(data is not null)
            {
                await dbSet.AddRangeAsync(data);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"There Something Wrong While Reading JSON Files {ex}");
        }
    }





}
