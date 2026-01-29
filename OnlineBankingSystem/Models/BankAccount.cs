using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineBankingSystem.Models
{
    public class BankAccount
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string AccountNumber { get; set; } // Logic to ensure uniqueness should be in Controller or Fluent API

        [Column(TypeName = "decimal(18,2)")] // Precision for currency
        public decimal Balance { get; set; }

        // Foreign Key to ApplicationUser
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } // Navigation Property
    }

    }

