using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.OrderModule;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Data.DataSeed
{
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
                var HasProducts = await _dbContext.Products.AnyAsync();
                var HasBrands = await _dbContext.ProductBrands.AnyAsync();
                var HasTypes = await _dbContext.ProductTypes.AnyAsync();
                var HasDeliveryMethods = await _dbContext.Set<DeliveryMethod>().AnyAsync();

                if (HasProducts && HasBrands && HasTypes && HasDeliveryMethods) return;

                if (!HasBrands)
                   await SeedDataFromJsonAsync<ProductBrand, int>("brands.json", _dbContext.ProductBrands);

                if (!HasTypes)
                   await SeedDataFromJsonAsync<ProductType, int>("types.json", _dbContext.ProductTypes);

                if (!HasProducts)
                   await SeedDataFromJsonAsync<Product, int>("products.json", _dbContext.Products);

                if (!HasDeliveryMethods)
                    await SeedDataFromJsonAsync<DeliveryMethod, int>("delivery.json", _dbContext.Set<DeliveryMethod>());

                await _dbContext.SaveChangesAsync();

            }
            catch (Exception ex)
            {

                Console.WriteLine($"Data Seeding Faild {ex}"); ;
            }
        }

        private async Task SeedDataFromJsonAsync<T , Tkey>(string fileName, DbSet<T> dbset) where T : BaseEntity<Tkey>
        {
            // D:\Route .Net\Eng Mariam Ali\Web API\Project\E-CommerceSolution\E-Commerce.Persistence\Data\DataSeed\JSONFiles\brands.json
            var FilePath = @"..\E-Commerce.Persistence\Data\DataSeed\JSONFiles\" + fileName;
            if (!File.Exists(FilePath)) return;

            try
            {
                using var dataStream = File.OpenRead(FilePath);
                var data = await JsonSerializer.DeserializeAsync<List<T>>(dataStream, new JsonSerializerOptions()
                {
                    PropertyNameCaseInsensitive = true
                });

                if(data is not null)
                    await dbset.AddRangeAsync(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while Reading Json File {ex}");
                return;

                throw;
            }
        }
    }
}
