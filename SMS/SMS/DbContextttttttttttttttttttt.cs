using Microsoft.EntityFrameworkCore;
using SMS.Models;

namespace SMS
{
    public class DbContextttttttttttttttttttt : DbContext
    {
        public DbContextttttttttttttttttttt(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Student>students { get; set; }
        public DbSet<Laptop>laptops { get; set; }
        public DbSet<Teacher> teachers { get; set; }
        public DbSet<Subject> subjects { get; set; }
        
    }
}
