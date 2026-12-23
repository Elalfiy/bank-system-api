using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankSystemApi.Models
{
    public class BankTransaction
    {
        public int Id { get; set; }

        // Deposit, Withdraw, TransferIn, TransferOut
        [MaxLength(20)]
        public string Type { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BalanceAfter { get; set; }

        [MaxLength(200)]
        public string? Note { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public int AccountId { get; set; }
        public Account? Account { get; set; }
    }
}
