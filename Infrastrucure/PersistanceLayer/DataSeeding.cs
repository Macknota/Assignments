using DomainLayer.Contracts;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using PersistanceLayer.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PersistanceLayer
{
    public class DataSeeding (StoreDbContext _storeDbContext) : IDataSeeding
    {
        public void DataSeed()
        {
            try
            {
                if (_storeDbContext.Database.GetPendingMigrations().Any())
                {
                    _storeDbContext.Database.Migrate();
                }

                if (!_storeDbContext.ProductBrand.Any())
                {
                    var productBrandsData = File.ReadAllText(@"..\Infrastrucure\PersistanceLayer\Data\DataSeed\brands.json");
                    // Convert String To C# Object

                    var brands = JsonSerializer.Deserialize<List<ProductBrand>>(productBrandsData);

                    if (brands is not null && brands.Any())
                    {
                        _storeDbContext.ProductBrand.AddRange(brands);
                    }

                }

                if (!_storeDbContext.ProductType.Any())
                {
                    var ProductTypeData = File.ReadAllText(@"..\Infrastrucure\PersistanceLayer\Data\DataSeed\types.json");
                    // Convert String To C# Object

                    var types = JsonSerializer.Deserialize<List<ProductType>>(ProductTypeData);

                    if (types is not null && types.Any())
                    {
                        _storeDbContext.ProductType.AddRange(types);
                    }

                }


                if (!_storeDbContext.Products.Any())
                {
                    var productData = File.ReadAllText(@"..\Infrastrucure\PersistanceLayer\Data\DataSeed\products.json");
                    // Convert String To C# Object

                    var products = JsonSerializer.Deserialize<List<Product>>(productData);

                    if (products is not null && products.Any())
                    {
                        _storeDbContext.Products.AddRange(products);
                    }

                }

                _storeDbContext.SaveChanges();
            }
            catch (Exception)
            {

                //ToDo
            }

        }
    }
}
