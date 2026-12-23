using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankSystemApi.Models
{
    public class Account
    {
        public int Id { get; set; }

        [MaxLength(20)]
        public string AccountNumber { get; set; } = string.Empty;

        // Savings or Current
        [MaxLength(20)]
        public string Type { get; set; } = "Savings";

        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public List<BankTransaction> Transactions { get; set; } = new();
    }
}
