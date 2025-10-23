using Bogus.DataSets;
using Microsoft.EntityFrameworkCore;
using Project.ENTITIES.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.CONF.Extensions
{
    public static class CategoryDataSeedExtension
    {

        public static void SeedCategories(ModelBuilder modelBuilder) {

            List<Category> categories = new();


            for (int i = 1; i < 30; i++)
            {

                Category c = new()
                {

                    ID = i,
                    CategoryName = new Commerce("tr").Categories(1)[0],
                    Description = new Lorem("tr").Sentence(10)
                };
                categories.Add(c);

            }
            modelBuilder.Entity<Category>().HasData(categories);
        }
    }
}
