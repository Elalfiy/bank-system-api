using System.ComponentModel.DataAnnotations;

namespace BankSystemApi.DTOs
{
    public class OpenAccountDto
    {
        [Required, RegularExpression("Savings|Current", ErrorMessage = "Type must be Savings or Current")]
        public string Type { get; set; } = "Savings";
    }

    public class AmountDto
    {
        [Range(1, 50000, ErrorMessage = "Amount must be from 1 to 50000")]
        public decimal Amount { get; set; }

        [MaxLength(200)]
        public string? Note { get; set; }
    }

    public class TransferDto
    {
        [Required]
        public string ToAccountNumber { get; set; } = string.Empty;

        [Range(1, 50000, ErrorMessage = "Amount must be from 1 to 50000")]
        public decimal Amount { get; set; }

        [MaxLength(200)]
        public string? Note { get; set; }
    }

    public class AccountReadDto
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TransactionReadDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public string? Note { get; set; }
        public DateTime Date { get; set; }
    }
}
