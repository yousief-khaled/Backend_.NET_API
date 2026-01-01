using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using talabatDomain.core.models;

namespace talapat.Reposatory.Data
{
    public static class storedataseeds
    {
        //seeding 
        public static async Task seedasync(Dpcontextt dp)
        {
            if (!dp.productBrands.Any())
            {
                //brands
                var branddata = File.ReadAllText("../talapat.Reposatory/Data/dataseed/brands.json");
                var brand = JsonSerializer.Deserialize<List<ProductBrand>>(branddata);
                if (brand?.Count > 0)
                {
                    foreach (var item in brand)
                    {
                        await dp.Set<ProductBrand>().AddAsync(item);
                    }
                    await dp.SaveChangesAsync();
                }
            }
            if (!dp.productTypes.Any())
            {
                //types
                var typesdata = File.ReadAllText("../talapat.Reposatory/Data/dataseed/types.json");
                var type = JsonSerializer.Deserialize<List<ProductType>>(typesdata);
                if (type?.Count > 0)
                {
                    foreach (var item in type)
                    {
                        await dp.Set<ProductType>().AddAsync(item);
                    }
                    await dp.SaveChangesAsync();
                }
            }
            if (!dp.products.Any())
            {
                //products
                var productdata = File.ReadAllText("../talapat.Reposatory/Data/dataseed/products.json");
                var product = JsonSerializer.Deserialize<List<product>>(productdata);
                if (product?.Count > 0)
                {
                    foreach (var item in product)
                    {
                        await dp.Set<product>().AddAsync(item);
                    }
                    await dp.SaveChangesAsync();
                }
            }

        }

    }
}
