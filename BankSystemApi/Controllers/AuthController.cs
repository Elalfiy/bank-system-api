using BankSystemApi.Data;
using BankSystemApi.DTOs;
using BankSystemApi.Models;
using BankSystemApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankSystemApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly BankDbContext _db;
        private readonly TokenService _tokens;

        public AuthController(BankDbContext db, TokenService tokens)
        {
            _db = db;
            _tokens = tokens;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var email = dto.Email.Trim().ToLower();

            if (await _db.Customers.AnyAsync(x => x.Email == email))
                return BadRequest(new { message = "This email is already used" });

            var customer = new Customer
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                Phone = dto.Phone.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();

            return Ok(ToToken(customer));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var email = dto.Email.Trim().ToLower();
            var customer = await _db.Customers.FirstOrDefaultAsync(x => x.Email == email);

            if (customer == null || !BCrypt.Net.BCrypt.Verify(dto.Password, customer.PasswordHash))
                return Unauthorized(new { message = "Wrong email or password" });

            return Ok(ToToken(customer));
        }

        private TokenDto ToToken(Customer c) => new TokenDto
        {
            Token = _tokens.Create(c),
            FullName = c.FullName,
            Email = c.Email
        };
    }
}
