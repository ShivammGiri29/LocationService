using Location_Management_Service.Models;
using Microsoft.EntityFrameworkCore;

namespace Location_Management_Service.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
       public DbSet<Country> countries { get; set; }
        public DbSet<State> states { get; set; }
        public DbSet<City> cities { get; set; }

        public DbSet<Branch> branches { get; set; }

    }
}
