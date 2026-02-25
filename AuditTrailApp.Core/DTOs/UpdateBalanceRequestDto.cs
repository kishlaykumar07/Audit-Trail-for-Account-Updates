using System.ComponentModel.DataAnnotations;

namespace AuditTrailApp.Core.DTOs
{
    /// <summary>
    /// Request DTO for updating account balance
    /// </summary>
    public class UpdateBalanceRequestDto
    {
        [Required]
        public int AccountId { get; set; }
        
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "New balance must be a positive value")]
        public decimal NewBalance { get; set; }
        
        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string ModifiedBy { get; set; } = string.Empty;
    }
}
