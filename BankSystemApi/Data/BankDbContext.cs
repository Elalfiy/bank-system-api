using BankSystemApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BankSystemApi.Data
{
    public class BankDbContext : DbContext
    {
        public BankDbContext(DbContextOptions<BankDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<BankTransaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>().HasIndex(x => x.Email).IsUnique();
            modelBuilder.Entity<Account>().HasIndex(x => x.AccountNumber).IsUnique();

            // keep the history if something is deleted by mistake
            modelBuilder.Entity<BankTransaction>()
                .HasOne(x => x.Account)
                .WithMany(x => x.Transactions)
                .HasForeignKey(x => x.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
