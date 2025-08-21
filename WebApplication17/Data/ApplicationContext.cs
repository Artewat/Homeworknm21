using Microsoft.EntityFrameworkCore;
using CountriesAndCitiesApi.Models;

namespace CountriesAndCitiesApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Country> Countries { get; set; }
        public DbSet<City> Cities { get; set; }
    }
}
