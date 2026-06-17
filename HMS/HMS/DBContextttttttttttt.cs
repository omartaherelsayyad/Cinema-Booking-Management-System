using HMS.Models;
using Microsoft.EntityFrameworkCore;

namespace HMS
{
    public class DBContextttttttttttt : DbContext
    {
        public DbSet<Guest> guests { get; set; }
        public DbSet<Staff> staffs { get; set; }
        public DbSet<Department> departments { get; set; }
        public DbSet<Room> rooms { get; set; }
        public DBContextttttttttttt(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Room>().HasIndex(r => r.RoomNumber).IsUnique();
        }
       
    }
}
