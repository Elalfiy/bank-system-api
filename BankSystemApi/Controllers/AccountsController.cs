using BankSystemApi.Data;
using BankSystemApi.DTOs;
using BankSystemApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BankSystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AccountsController : ControllerBase
    {
        private readonly BankDbContext _db;

        public AccountsController(BankDbContext db)
        {
            _db = db;
        }

        private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // the customer can see only his accounts
        private Task<Account?> MyAccount(int id) =>
            _db.Accounts.FirstOrDefaultAsync(x => x.Id == id && x.CustomerId == UserId);

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Accounts
                .Where(x => x.CustomerId == UserId)
                .OrderBy(x => x.Id)
                .Select(x => ToDto(x))
                .ToListAsync();

            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var acc = await MyAccount(id);
            if (acc == null) return NotFound(new { message = "Account not found" });

            return Ok(ToDto(acc));
        }

        [HttpPost]
        public async Task<IActionResult> Open(OpenAccountDto dto)
        {
            if (await _db.Accounts.CountAsync(x => x.CustomerId == UserId) >= 5)
                return BadRequest(new { message = "You can't have more than 5 accounts" });

            var acc = new Account
            {
                AccountNumber = await NewNumber(),
                Type = dto.Type,
                CustomerId = UserId
            };

            _db.Accounts.Add(acc);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = acc.Id }, ToDto(acc));
        }

        [HttpGet("{id}/transactions")]
        public async Task<IActionResult> Transactions(int id)
        {
            var acc = await MyAccount(id);
            if (acc == null) return NotFound(new { message = "Account not found" });

            var list = await _db.Transactions
                .Where(x => x.AccountId == id)
                .OrderByDescending(x => x.Date).ThenByDescending(x => x.Id)
                .Select(x => new TransactionReadDto
                {
                    Id = x.Id,
                    Type = x.Type,
                    Amount = x.Amount,
                    BalanceAfter = x.BalanceAfter,
                    Note = x.Note,
                    Date = x.Date
                })
                .ToListAsync();

            return Ok(list);
        }

        [HttpPost("{id}/deposit")]
        public async Task<IActionResult> Deposit(int id, AmountDto dto)
        {
            var acc = await MyAccount(id);
            if (acc == null) return NotFound(new { message = "Account not found" });

            acc.Balance += dto.Amount;
            AddTransaction(acc, "Deposit", dto.Amount, dto.Note);
            await _db.SaveChangesAsync();

            return Ok(ToDto(acc));
        }

        [HttpPost("{id}/withdraw")]
        public async Task<IActionResult> Withdraw(int id, AmountDto dto)
        {
            var acc = await MyAccount(id);
            if (acc == null) return NotFound(new { message = "Account not found" });

            if (dto.Amount > acc.Balance)
                return BadRequest(new { message = "Not enough balance" });

            acc.Balance -= dto.Amount;
            AddTransaction(acc, "Withdraw", dto.Amount, dto.Note);
            await _db.SaveChangesAsync();

            return Ok(ToDto(acc));
        }

        [HttpPost("{id}/transfer")]
        public async Task<IActionResult> Transfer(int id, TransferDto dto)
        {
            var from = await MyAccount(id);
            if (from == null) return NotFound(new { message = "Account not found" });

            var to = await _db.Accounts.FirstOrDefaultAsync(x => x.AccountNumber == dto.ToAccountNumber.Trim());
            if (to == null) return NotFound(new { message = "The other account number is wrong" });

            if (to.Id == from.Id)
                return BadRequest(new { message = "You can't transfer to the same account" });

            if (dto.Amount > from.Balance)
                return BadRequest(new { message = "Not enough balance" });

            // both sides are saved together or nothing is saved
            using var tr = await _db.Database.BeginTransactionAsync();

            from.Balance -= dto.Amount;
            to.Balance += dto.Amount;
            AddTransaction(from, "TransferOut", dto.Amount, dto.Note ?? "To " + to.AccountNumber);
            AddTransaction(to, "TransferIn", dto.Amount, dto.Note ?? "From " + from.AccountNumber);

            await _db.SaveChangesAsync();
            await tr.CommitAsync();

            return Ok(ToDto(from));
        }

        private void AddTransaction(Account acc, string type, decimal amount, string? note)
        {
            _db.Transactions.Add(new BankTransaction
            {
                AccountId = acc.Id,
                Type = type,
                Amount = amount,
                BalanceAfter = acc.Balance,
                Note = note
            });
        }

        private async Task<string> NewNumber()
        {
            string number;
            do
            {
                number = "EG1" + Random.Shared.Next(0, 999999999).ToString("D9");
            } while (await _db.Accounts.AnyAsync(x => x.AccountNumber == number));

            return number;
        }

        private static AccountReadDto ToDto(Account x) => new AccountReadDto
        {
            Id = x.Id,
            AccountNumber = x.AccountNumber,
            Type = x.Type,
            Balance = x.Balance,
            CreatedAt = x.CreatedAt
        };
    }
}
