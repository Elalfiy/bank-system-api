using BankSystemApi.Models;

namespace BankSystemApi.Data
{
    public static class SeedData
    {
        // test account so anyone can try the api
        public static void Add(BankDbContext db)
        {
            if (db.Customers.Any())
                return;

            var me = new Customer
            {
                FullName = "Youssef Elalfy",
                Email = "youssefelalfiy1@gmail.com",
                Phone = "01000000000",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456")
            };

            var savings = new Account { AccountNumber = "EG1000000001", Type = "Savings", Balance = 15000, Customer = me };
            var current = new Account { AccountNumber = "EG1000000002", Type = "Current", Balance = 3500, Customer = me };

            savings.Transactions.Add(new BankTransaction { Type = "Deposit", Amount = 15000, BalanceAfter = 15000, Note = "First deposit" });
            current.Transactions.Add(new BankTransaction { Type = "Deposit", Amount = 4000, BalanceAfter = 4000, Note = "Salary" });
            current.Transactions.Add(new BankTransaction { Type = "Withdraw", Amount = 500, BalanceAfter = 3500, Note = "ATM" });

            var other = new Customer
            {
                FullName = "Test Customer",
                Email = "test@bank.com",
                Phone = "01100000000",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456")
            };
            var otherAcc = new Account { AccountNumber = "EG1000000003", Type = "Savings", Balance = 2000, Customer = other };
            otherAcc.Transactions.Add(new BankTransaction { Type = "Deposit", Amount = 2000, BalanceAfter = 2000, Note = "First deposit" });

            db.Customers.AddRange(me, other);
            db.Accounts.AddRange(savings, current, otherAcc);
            db.SaveChanges();
        }
    }
}
