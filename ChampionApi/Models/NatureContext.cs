using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChampionApi.Models
{
    public class NatureContext : DbContext
    {
        public DbSet<Event> Events { get; set; }
        public DbSet<LabTest> LabTests { get; set; }
        public DbSet<Logger> Loggers { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<MaterialPart> MaterialParts { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<PartStep> PartSteps { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<RecipeItem> RecipeItems { get; set; }
        public DbSet<TechnologyCard> TechnologyCards { get; set; }
        public DbSet<TechnologyStep> TechnologySteps { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<WorkPart> WorkParts { get; set; }


        public NatureContext(DbContextOptions<NatureContext> options)
          : base(options)
        {
            // Внутри конструктора обычно ничего не пишут
            // Вся настройка происходит через options
        }


    }
}
