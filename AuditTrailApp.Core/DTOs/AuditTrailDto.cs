namespace AuditTrailApp.Core.DTOs
{
    /// <summary>
    /// Data Transfer Object for AuditTrail
    /// </summary>
    public class AuditTrailDto
    {
        public int AuditId { get; set; }
        public int AccountId { get; set; }
        public decimal OldBalance { get; set; }
        public decimal NewBalance { get; set; }
        public string ModifiedBy { get; set; } = string.Empty;
        public DateTime ModifiedDate { get; set; }
        public string? AccountNumber { get; set; }
        public string? AccountHolderName { get; set; }
    }
}
