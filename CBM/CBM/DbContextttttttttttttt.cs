using CBM.Models;
using Microsoft.EntityFrameworkCore;

namespace CBM
{
    public class DbContextttttttttttttt : DbContext
    {
        public DbSet<Customer>customers { get; set; }
        public DbSet<Hall> halls { get; set; }
        public DbSet<Movie> movies {  get; set; }
        public DbSet<Ticket> tickets { get; set; }
        public DbContextttttttttttttt(DbContextOptions options) : base(options)
        {

        }

       
    }
}
