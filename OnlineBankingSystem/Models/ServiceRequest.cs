using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static OnlineBankingSystem.Models.Enum;

namespace OnlineBankingSystem.Models
{
    public class ServiceRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public ServiceRequestType RequestType { get; set; } // Enum: ChequeBook, ChangeAddress, StopPayment

        [Required]
        public string Description { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.Now;

        public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Pending; // Default to Pending

        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }
    }
}
