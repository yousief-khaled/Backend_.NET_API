using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using talabatDomain.core.models;
using talapat.Reposatory.Data.Configurations;

namespace talapat.Reposatory.Data
{
    public class Dpcontextt : DbContext
    {
        public Dpcontextt(DbContextOptions<Dpcontextt> option):base(option) {
        
        
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {    //fluntapi 
            //modelBuilder.ApplyConfiguration(new productconfig());
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly()); //excuting configrations all of them.
            base.OnModelCreating(modelBuilder);
        }
        public DbSet<product> products { get; set; }
        public DbSet<ProductType> productTypes { get; set; }
        public DbSet<ProductBrand> productBrands { get; set; }
    }
}
