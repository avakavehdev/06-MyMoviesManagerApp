using Microsoft.EntityFrameworkCore;
using MM_WPF.Models;


namespace MM_WPF.Data
{
    public class MyDbContext : DbContext
    {
        public DbSet<Movie> Movies { get; set; }
        public MyDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {

        }
    }
}
