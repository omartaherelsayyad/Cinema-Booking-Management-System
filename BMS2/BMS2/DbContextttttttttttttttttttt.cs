using BMS2.Models;
using Microsoft.EntityFrameworkCore;

namespace BMS2
{
    public class DbContextttttttttttttttttttt : DbContext
    {
        public DbSet<Customer> customers { get; set; }
        public DbSet<Account> accounts { get; set; }
        public DbSet<Transaction> transactions { get; set; }
        public DbSet<BankCard> bankCards { get; set; }
        public DbSet<Branch> branches { get; set; }
        public DbSet<Employee> employees { get; set; }
        public DbContextttttttttttttttttttt(DbContextOptions options) : base(options)
        {

        }

        
    }
}
