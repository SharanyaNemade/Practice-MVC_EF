using Microsoft.EntityFrameworkCore;
using MVC_EF.Models;

namespace MVC_EF.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options
            ) : base(options)
        {

        }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Manager> Managers { get; set; }

    }
}
