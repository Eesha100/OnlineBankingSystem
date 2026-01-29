using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static OnlineBankingSystem.Models.Enum;

namespace OnlineBankingSystem.Models
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        // Foreign Key: Sender
        public int FromAccountId { get; set; }
        [ForeignKey("FromAccountId")]
        public virtual BankAccount FromAccount { get; set; }

        // Foreign Key: Receiver
        public int ToAccountId { get; set; }
        [ForeignKey("ToAccountId")]
        public virtual BankAccount ToAccount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        public TransactionStatus Status { get; set; } // Enum: Success/Failed
    }
}

